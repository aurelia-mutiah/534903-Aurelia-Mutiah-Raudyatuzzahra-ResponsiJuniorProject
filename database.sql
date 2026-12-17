-- Jalankan di Query Tool database developer_tracker (buat database dahulu).
-- Tidak menghapus data yang sudah ada.
BEGIN;
CREATE TABLE IF NOT EXISTS proyek (
    id_proyek VARCHAR(20) PRIMARY KEY,
    nama_proyek VARCHAR(100) NOT NULL,
    client VARCHAR(100) NOT NULL,
    budget NUMERIC(15,2) NOT NULL CHECK (budget >= 0)
);
CREATE TABLE IF NOT EXISTS developer (
    id_developer SERIAL PRIMARY KEY,
    nama_dev VARCHAR(100) NOT NULL,
    id_proyek VARCHAR(20) NOT NULL REFERENCES proyek(id_proyek),
    status_kontrak VARCHAR(20) NOT NULL CHECK (status_kontrak IN ('Freelance','Fulltime')),
    fitur_selesai INTEGER NOT NULL CHECK (fitur_selesai BETWEEN 0 AND 100000),
    jumlah_bug INTEGER NOT NULL CHECK (jumlah_bug BETWEEN 0 AND 100000),
    skor NUMERIC(18,2) NOT NULL,
    total_gaji NUMERIC(30,2) NOT NULL
);
INSERT INTO proyek (id_proyek,nama_proyek,client,budget) VALUES
('P-001','Web Company Profile','CV Sejahtera',8000000),
('P-002','Sistem Parkir QR','Dinas Perhubungan',15000000),
('P-003','IoT Agriculture App','Tani Maju Indonesia',25000000),
('P-004','E-Commerce Startup','PT Maju Mundur',100000000),
('P-005','AI Fraud Detection','Unicorn Fintech',150000000)
ON CONFLICT (id_proyek) DO NOTHING;
COMMIT;
-- Data developer awal sengaja kosong agar bisa menguji INSERT dari Form.
SELECT * FROM proyek ORDER BY id_proyek;
SELECT * FROM developer ORDER BY id_developer;

CREATE OR REPLACE FUNCTION fn_performa()
RETURNS TABLE
(
    id_developer INTEGER,
    nama_dev VARCHAR,
    id_proyek VARCHAR,
    nama_proyek VARCHAR,
    status_kontrak VARCHAR,
    fitur_selesai INTEGER,
    jumlah_bug INTEGER,
    skor NUMERIC,
    total_gaji NUMERIC
)
LANGUAGE SQL
AS $$
    SELECT
        d.id_developer::INTEGER,
        d.nama_dev::VARCHAR,
        d.id_proyek::VARCHAR,
        p.nama_proyek::VARCHAR,
        d.status_kontrak::VARCHAR,
        d.fitur_selesai::INTEGER,
        d.jumlah_bug::INTEGER,
        d.skor::NUMERIC,
        d.total_gaji::NUMERIC
    FROM developer d
    JOIN proyek p
        ON d.id_proyek = p.id_proyek
    ORDER BY d.id_developer;
$$;