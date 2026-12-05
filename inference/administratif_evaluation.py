from __future__ import annotations

from typing import ClassVar

from inference.membership import MembershipFunction
from inference.subsystem import FuzzySets, Output, Subsystem

SETS: FuzzySets = {
    "status": {
        "Aktif Normal": (MembershipFunction.singleton, (0.0,)),
        "Cuti Non-Akademik": (MembershipFunction.singleton, (1.0,)),
        "Cuti Akademik": (MembershipFunction.singleton, (2.0,)),
        "Mangkir 1x": (MembershipFunction.singleton, (3.0,)),
        "Mangkir Beruntun": (MembershipFunction.singleton, (4.0,)),
    },
    "sisa_masa_studi": {
        "Habis": (MembershipFunction.linear_down, (0.5, 1.0)),
        "Kritis": (MembershipFunction.triangle, (0.5, 1.0, 2.0)),
        "Menipis": (MembershipFunction.trapezoid, (1.5, 2.0, 3.0, 4.0)),
        "Longgar": (MembershipFunction.linear_up, (3.0, 4.0)),
    },
}


class Administratif(Subsystem):
    sets: ClassVar[FuzzySets] = SETS

    def values(self) -> dict[str, float] | None:
        if not self.fitur["periode"]:
            return None
        return {
            "status": self.fitur["status_kode"],
            "sisa_masa_studi": self.fitur["sisa"],
        }

    def rules(self, mu, values):
        active = []

        # Aktif Normal
        alpha = min(
            mu["status"]["Aktif Normal"],
            mu["sisa_masa_studi"]["Longgar"],
        )
        if alpha > 0:
            active.append((alpha, Output.AMAN))
        alpha = min(
            mu["status"]["Aktif Normal"],
            mu["sisa_masa_studi"]["Menipis"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["status"]["Aktif Normal"],
            mu["sisa_masa_studi"]["Kritis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["status"]["Aktif Normal"],
            mu["sisa_masa_studi"]["Habis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        # Cuti Non-Akademik
        alpha = min(
            mu["status"]["Cuti Non-Akademik"],
            mu["sisa_masa_studi"]["Longgar"],
        )
        if alpha > 0:
            active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["status"]["Cuti Non-Akademik"],
            mu["sisa_masa_studi"]["Menipis"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["status"]["Cuti Non-Akademik"],
            mu["sisa_masa_studi"]["Kritis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["status"]["Cuti Non-Akademik"],
            mu["sisa_masa_studi"]["Habis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        # Cuti Akademik
        alpha = min(
            mu["status"]["Cuti Akademik"],
            mu["sisa_masa_studi"]["Longgar"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["status"]["Cuti Akademik"],
            mu["sisa_masa_studi"]["Menipis"],
        )
        if alpha > 0:
            active.append((alpha, Output.SEDANG))
        alpha = min(
            mu["status"]["Cuti Akademik"],
            mu["sisa_masa_studi"]["Kritis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["status"]["Cuti Akademik"],
            mu["sisa_masa_studi"]["Habis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        # Mangkir 1x
        alpha = min(
            mu["status"]["Mangkir 1x"],
            mu["sisa_masa_studi"]["Longgar"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["status"]["Mangkir 1x"],
            mu["sisa_masa_studi"]["Menipis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["status"]["Mangkir 1x"],
            mu["sisa_masa_studi"]["Kritis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["status"]["Mangkir 1x"],
            mu["sisa_masa_studi"]["Habis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        # Mangkir Beruntun
        alpha = min(
            mu["status"]["Mangkir Beruntun"],
            mu["sisa_masa_studi"]["Longgar"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["status"]["Mangkir Beruntun"],
            mu["sisa_masa_studi"]["Menipis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["status"]["Mangkir Beruntun"],
            mu["sisa_masa_studi"]["Kritis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["status"]["Mangkir Beruntun"],
            mu["sisa_masa_studi"]["Habis"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))

        return active
