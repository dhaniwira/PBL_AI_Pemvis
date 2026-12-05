from __future__ import annotations

from typing import ClassVar

from inference.membership import MembershipFunction
from inference.subsystem import FuzzySets, Output, Subsystem

SETS: FuzzySets = {
    "alfa_mk": {
        "Sedikit": (MembershipFunction.linear_down, (8.0, 10.0)),
        "Sedang": (MembershipFunction.trapezoid, (8.0, 10.0, 18.0, 20.0)),
        "Banyak": (MembershipFunction.linear_up, (18.0, 20.0)),
    },
    "akumulasi_menit": {
        "Sedikit": (MembershipFunction.linear_down, (325.0, 375.0)),
        "Sedang": (MembershipFunction.trapezoid, (325.0, 375.0, 700.0, 750.0)),
        "Banyak (SP I)": (MembershipFunction.trapezoid, (700.0, 750.0, 1450.0, 1500.0)),
        "Kritis (SP II/III/DO)": (MembershipFunction.linear_up, (1450.0, 1500.0)),
    },
    "jam_gabungan": {
        "Sedikit": (MembershipFunction.linear_down, (33.0, 38.0)),
        "Sedang": (MembershipFunction.trapezoid, (33.0, 38.0, 70.0, 76.0)),
        "Banyak": (MembershipFunction.trapezoid, (70.0, 76.0, 108.0, 114.0)),
        "Melebihi Batas": (MembershipFunction.linear_up, (108.0, 114.0)),
    },
}


class Kehadiran(Subsystem):
    sets: ClassVar[FuzzySets] = SETS

    def values(self) -> dict[str, float] | None:
        if not self.fitur["jumlah_mk"]:
            return None
        return {
            "alfa_mk": self.fitur["max_alfa"],
            "akumulasi_menit": self.fitur["menit"],
            "jam_gabungan": self.fitur["jam"],
        }

    def rules(self, mu, values):
        active = []

        # Alfa Sedikit
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.AMAN))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedikit"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        # Alfa Sedang
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Sedang"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        # Alfa Banyak
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Sedikit"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Sedang"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Banyak (SP I)"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Sedikit"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Sedang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Banyak"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["alfa_mk"]["Banyak"],
            mu["akumulasi_menit"]["Kritis (SP II/III/DO)"],
            mu["jam_gabungan"]["Melebihi Batas"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))

        return active
