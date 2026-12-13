"""
Koneksi SQL Server ke database.mdf yang berada satu folder dengan file ini.
Membutuhkan SQL Server Express/LocalDB dan ODBC Driver for SQL Server.
"""
from pathlib import Path
import pyodbc


DRIVER = "ODBC Driver 17 for SQL Server"
SERVER = r"(localdb)\MSSQLLocalDB"
DATABASE_NAME = "FuzzySugenoPNJ"
TRUST_SERVER_CERTIFICATE = "yes"


class Database:
    """Mengelola koneksi ke database SQL Server berbasis file MDF."""

    def __init__(self, mdf_path=None):
        self.base_dir = Path(__file__).resolve().parent
        self.mdf_path = Path(mdf_path).resolve() if mdf_path else self.base_dir / "database.mdf"
        self.ldf_path = self.mdf_path.with_name("database_log.ldf")

    def _connection_string(self):
        if not self.mdf_path.is_file():
            raise FileNotFoundError(
                f"File database MDF tidak ditemukan: {self.mdf_path}"
            )

        return (
            f"DRIVER={{{DRIVER}}};"
            f"SERVER={SERVER};"
            f"AttachDbFilename={self.mdf_path};"
            "Trusted_Connection=yes;"
            f"TrustServerCertificate={TRUST_SERVER_CERTIFICATE};"
        )

    def init_database(self):
        """Membuat database MDF jika belum tersedia, lalu menghubungkannya."""

        # Jika MDF belum ada, buat database untuk pertama kali.
        if not self.mdf_path.is_file():
            master_conn_str = (
                f"DRIVER={{{DRIVER}}};"
                f"SERVER={SERVER};"
                "DATABASE=master;"
                "Trusted_Connection=yes;"
                f"TrustServerCertificate={TRUST_SERVER_CERTIFICATE};"
            )

            mdf_sql = str(self.mdf_path).replace("'", "''")
            ldf_sql = str(self.ldf_path).replace("'", "''")
            database_name = DATABASE_NAME.replace("]", "]]")
            logical_name = DATABASE_NAME.replace("'", "''")
            with pyodbc.connect(
                master_conn_str,
                autocommit=True
            ) as conn:
                cursor = conn.cursor()
                # Pastikan nama database belum digunakan.
                cursor.execute(
                    "SELECT COUNT(*) FROM sys.databases WHERE name = ?",
                    (DATABASE_NAME,)
                )
                if cursor.fetchone()[0] > 0:
                    cursor.execute(f"ALTER DATABASE [{DATABASE_NAME}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE")
                    cursor.execute(f"EXEC sp_detach_db @dbname = N'{DATABASE_NAME}'")

                cursor.execute(
                    f"""
                    CREATE DATABASE [{database_name}]
                    ON PRIMARY (
                        NAME = N'{logical_name}',
                        FILENAME = N'{mdf_sql}'
                    )
                    LOG ON (
                        NAME = N'{logical_name}_log',
                        FILENAME = N'{ldf_sql}'
                    )
                    """
                )
            print(f"Database berhasil dibuat: {self.mdf_path}")
        else:
            print(f"Database sudah tersedia: {self.mdf_path}")
        # Gunakan AttachDbFilename untuk menghubungkan database.
        connection_string = (
            f"DRIVER={{{DRIVER}}};"
            f"SERVER={SERVER};"
            f"AttachDbFilename={self.mdf_path};"
            f"DATABASE={DATABASE_NAME};"
            "Trusted_Connection=yes;"
            f"TrustServerCertificate={TRUST_SERVER_CERTIFICATE};"
        )
        with pyodbc.connect(connection_string) as conn:
            print(f"Berhasil terhubung ke: {DATABASE_NAME}")
        return connection_string

    def connect(self):
        """Membuka dan mengembalikan koneksi pyodbc."""
        return pyodbc.connect(self._connection_string(), autocommit=False)

    def test_connection(self):
        """Memastikan koneksi berhasil dan menampilkan nama database."""
        with self.connect() as connection:
            cursor = connection.cursor()
            cursor.execute("SELECT DB_NAME()")
            row = cursor.fetchone()
            return row[0] if row else None
