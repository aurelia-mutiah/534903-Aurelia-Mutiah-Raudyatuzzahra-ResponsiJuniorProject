using Npgsql;
using System.Data;

namespace DeveloperTracker;

public static class Database
{
    private const string ConnString =
        "Host=localhost;Port=5432;Database=DEVELOPER_TRACKER;Username=postgres;Password=informatika";

    private static NpgsqlConnection Open()
    {
        var conn = new NpgsqlConnection(ConnString);

        try
        {
            conn.Open();
            return conn;
        }
        catch
        {
            conn.Dispose();
            throw;
        }
    }

    private static DataTable Query(string sql)
    {
        using var conn = Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        using var adapter = new NpgsqlDataAdapter(cmd);

        var dt = new DataTable();

        adapter.Fill(dt);

        return dt;
    }

    public static DataTable LoadProyek()
    {
        return Query(@"
            SELECT id_proyek, nama_proyek, budget
            FROM proyek
            ORDER BY id_proyek");
    }

    public static DataTable LoadDeveloper()
    {
        return Query(@"
            SELECT d.id_developer,
                   d.nama_dev,
                   d.id_proyek,
                   p.nama_proyek,
                   d.status_kontrak,
                   d.fitur_selesai,
                   d.jumlah_bug,
                   d.skor,
                   d.total_gaji
            FROM developer d
            JOIN proyek p ON d.id_proyek = p.id_proyek
            ORDER BY d.id_developer");
    }

    public static void Simpan(Developer d, bool update)
    {
        using var conn = Open();
        using var tx = conn.BeginTransaction();

        using var budgetCmd = new NpgsqlCommand(
            "SELECT budget FROM proyek WHERE id_proyek = @proyek",
            conn, tx);

        budgetCmd.Parameters.AddWithValue("proyek", d.IdProyek);

        object? hasil = budgetCmd.ExecuteScalar();

        if (hasil == null || hasil == DBNull.Value)
        {
            throw new InvalidOperationException(
                "Proyek tidak ditemukan.");
        }

        decimal budget = Convert.ToDecimal(hasil);

        string sql;

        if (update)
        {
            sql = @"UPDATE developer SET
                    nama_dev = @nama,
                    id_proyek = @proyek,
                    status_kontrak = @status,
                    fitur_selesai = @fitur,
                    jumlah_bug = @bug,
                    skor = @skor,
                    total_gaji = @gaji
                    WHERE id_developer = @id";
        }
        else
        {
            sql = @"INSERT INTO developer
                    (nama_dev, id_proyek, status_kontrak,
                     fitur_selesai, jumlah_bug, skor, total_gaji)
                    VALUES
                    (@nama, @proyek, @status,
                     @fitur, @bug, @skor, @gaji)";
        }

        using var cmd = new NpgsqlCommand(sql, conn, tx);

        cmd.Parameters.AddWithValue("nama", d.Nama);
        cmd.Parameters.AddWithValue("proyek", d.IdProyek);
        cmd.Parameters.AddWithValue("status", d.Status);
        cmd.Parameters.AddWithValue("fitur", d.Fitur);
        cmd.Parameters.AddWithValue("bug", d.Bug);

        cmd.Parameters.AddWithValue(
            "skor", Math.Round(d.HitungSkor(), 2));

        cmd.Parameters.AddWithValue(
            "gaji", Math.Round(d.HitungGaji(budget), 2));

        if (update)
        {
            cmd.Parameters.AddWithValue("id", d.Id);
        }

        if (cmd.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException(
                "Data gagal disimpan atau tidak ditemukan.");
        }

        tx.Commit();
    }

    public static void Delete(int id)
    {
        using var conn = Open();

        using var cmd = new NpgsqlCommand(
            "DELETE FROM developer WHERE id_developer = @id",
            conn);

        cmd.Parameters.AddWithValue("id", id);

        if (cmd.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException(
                "Data tidak ditemukan.");
        }
    }
}