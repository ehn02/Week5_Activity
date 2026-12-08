using System.Reflection;
using System.Runtime.InteropServices;

namespace Week5_Activity.Students;

internal static class SqliteNative
{
    internal const int Ok = 0;
    internal const int Row = 100;
    internal const int Done = 101;

    static SqliteNative()
    {
        NativeLibrary.SetDllImportResolver(typeof(SqliteNative).Assembly, Resolve);
    }

    private static IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? path)
    {
        if (libraryName != "sqlite3") return IntPtr.Zero;
        string nativeName = OperatingSystem.IsWindows() ? "e_sqlite3" : "libsqlite3.so.0";
        return NativeLibrary.Load(nativeName, assembly, path);
    }

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_open_v2")]
    internal static extern int Open([MarshalAs(UnmanagedType.LPUTF8Str)] string filename,
        out IntPtr db, int flags, IntPtr vfs);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_close")]
    internal static extern int Close(IntPtr db);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_prepare_v2")]
    internal static extern int Prepare(IntPtr db, [MarshalAs(UnmanagedType.LPUTF8Str)] string sql,
        int length, out IntPtr statement, IntPtr tail);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_finalize")]
    internal static extern int Finalize(IntPtr statement);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_step")]
    internal static extern int Step(IntPtr statement);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_bind_text")]
    internal static extern int BindText(IntPtr statement, int index,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string value, int bytes, IntPtr destructor);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_bind_int")]
    internal static extern int BindInt(IntPtr statement, int index, int value);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_bind_int64")]
    internal static extern int BindInt64(IntPtr statement, int index, long value);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_column_int")]
    internal static extern int ColumnInt(IntPtr statement, int column);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_column_int64")]
    internal static extern long ColumnInt64(IntPtr statement, int column);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_column_text")]
    internal static extern IntPtr ColumnText(IntPtr statement, int column);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_last_insert_rowid")]
    internal static extern long LastInsertRowId(IntPtr db);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_changes")]
    internal static extern int Changes(IntPtr db);

    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl, EntryPoint = "sqlite3_errmsg")]
    internal static extern IntPtr ErrorMessage(IntPtr db);
}

public sealed class StudentDatabaseException : Exception
{
    public StudentDatabaseException(string message) : base(message) { }
}

internal sealed class SqliteDatabase : IDisposable
{
    private IntPtr _db;

    internal SqliteDatabase(string path)
    {
        int result = SqliteNative.Open(path, out _db, 6, IntPtr.Zero); // READWRITE | CREATE
        if (result != SqliteNative.Ok)
        {
            string message = _db == IntPtr.Zero ? "SQLite could not open the database."
                : Marshal.PtrToStringUTF8(SqliteNative.ErrorMessage(_db)) ?? "SQLite open failed.";
            Dispose();
            throw new StudentDatabaseException(message);
        }
    }

    internal IntPtr Handle => _db;

    internal SqliteStatement Prepare(string sql)
    {
        int result = SqliteNative.Prepare(_db, sql, -1, out IntPtr statement, IntPtr.Zero);
        if (result != SqliteNative.Ok)
        {
            if (statement != IntPtr.Zero) SqliteNative.Finalize(statement);
            throw Error();
        }
        return new SqliteStatement(this, statement);
    }

    internal StudentDatabaseException Error() => new(
        Marshal.PtrToStringUTF8(SqliteNative.ErrorMessage(_db)) ?? "SQLite error.");

    public void Dispose()
    {
        if (_db == IntPtr.Zero) return;
        SqliteNative.Close(_db);
        _db = IntPtr.Zero;
    }
}

internal sealed class SqliteStatement : IDisposable
{
    private readonly SqliteDatabase _database;
    private IntPtr _statement;

    internal SqliteStatement(SqliteDatabase database, IntPtr statement)
    {
        _database = database;
        _statement = statement;
    }

    internal void Text(int index, string value) => Check(SqliteNative.BindText(
        _statement, index, value, -1, new IntPtr(-1))); // SQLITE_TRANSIENT
    internal void Int(int index, int value) => Check(SqliteNative.BindInt(_statement, index, value));
    internal void Int64(int index, long value) => Check(SqliteNative.BindInt64(_statement, index, value));

    internal int Step()
    {
        int result = SqliteNative.Step(_statement);
        if (result is not (SqliteNative.Row or SqliteNative.Done)) throw _database.Error();
        return result;
    }

    internal long ColumnInt64(int index) => SqliteNative.ColumnInt64(_statement, index);
    internal int ColumnInt(int index) => SqliteNative.ColumnInt(_statement, index);
    internal string ColumnText(int index) =>
        Marshal.PtrToStringUTF8(SqliteNative.ColumnText(_statement, index)) ?? "";

    private void Check(int result)
    {
        if (result != SqliteNative.Ok) throw _database.Error();
    }

    public void Dispose()
    {
        if (_statement == IntPtr.Zero) return;
        SqliteNative.Finalize(_statement);
        _statement = IntPtr.Zero;
    }
}
