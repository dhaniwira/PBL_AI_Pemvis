"""
Entry point aplikasi Fuzzy Sugeno.
Contoh: python main.py --migration --analyze
"""
import argparse

from database import Database
from migration import Migration
from inference import FuzzySugenoInference


class Application:
    """Mengatur alur utama aplikasi."""

    def __init__(self):
        self.database = Database()
        self.migration = Migration(database=self.database)
        self.inference = FuzzySugenoInference()

    def run(self, init=False, migration=False, analyze=False):
        if init:
            print("Memeriksa/membuat database...")
            self.database.init_database()

        print("Memeriksa koneksi database...")
        database_name = self.database.test_connection()
        print(f"Koneksi berhasil ke database: {database_name}")

        if migration:
            print("Menjalankan migration...")
            self.migration.run()

        if analyze:
            print("Menjalankan analisis...")
            hasil = self.inference.analyze()
            jumlah = self.inference.simpan_hasil(hasil)
            print(f"Analisis selesai: {jumlah} hasil disimpan.")
            for baris in hasil:
                print(
                    f"{baris['nim']} {baris['nama']}: "
                    f"{baris['profil_risiko']} "
                    f"(z={baris['z_value_override'] if baris['z_value_override'] is not None else baris['z_value']})"
                )


def main():
    parser = argparse.ArgumentParser(description="Fuzzy Sugeno PNJ")
    parser.add_argument("--init", action="store_true", help="buat file database.mdf bila belum ada")
    parser.add_argument("--migration", action="store_true", help="buat skema database bila belum ada")
    parser.add_argument("--analyze", action="store_true", help="jalankan analisis dan simpan hasilnya")
    args = parser.parse_args()

    if not (args.init or args.migration or args.analyze):
        parser.print_help()
        return

    Application().run(init=args.init, migration=args.migration, analyze=args.analyze)


if __name__ == "__main__":
    try:
        main()
    except Exception as error:
        print(f"Terjadi kesalahan: {error}")
        raise
