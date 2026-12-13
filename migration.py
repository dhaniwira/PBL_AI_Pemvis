"""
Menjalankan seluruh batch DDL dari migration.sql.
Batch dipisahkan menggunakan baris GO seperti pada SQL Server Management Studio.
"""
from pathlib import Path
import re

from database import Database


class Migration:
    """Membaca dan mengeksekusi skrip migrasi skema database."""

    def __init__(self, database=None, sql_file=None):
        self.database = database or Database()
        self.sql_file = Path(sql_file) if sql_file else Path(__file__).resolve().parent / "migration.sql"

    def _read_batches(self):
        if not self.sql_file.is_file():
            raise FileNotFoundError(f"File migration tidak ditemukan: {self.sql_file}")

        sql = self.sql_file.read_text(encoding="utf-8-sig")
        # GO harus berdiri sendiri pada satu baris.
        batches = re.split(r"(?im)^\s*GO\s*(?:--.*)?$", sql)
        return [batch.strip() for batch in batches if batch.strip()]

    def run(self):
        """Menjalankan migrasi secara transaksional sejauh didukung SQL Server."""
        batches = self._read_batches()
        connection = self.database.connect()

        try:
            cursor = connection.cursor()
            cursor.execute("SELECT CASE WHEN OBJECT_ID('dbo.Master_Jenjang', 'U') IS NULL THEN 0 ELSE 1 END")
            if cursor.fetchone()[0]:
                print("Migration dilewati: skema sudah ada.")
                return

            for batch in batches:
                cursor.execute(batch)
            connection.commit()
            print(f"Migration berhasil: {len(batches)} batch DDL dijalankan.")
        except Exception:
            connection.rollback()
            raise
        finally:
            connection.close()
