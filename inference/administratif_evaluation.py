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
        return [
            # Aktif Normal
            (
                min(mu["status"]["Aktif Normal"], mu["sisa_masa_studi"]["Longgar"]),
                Output.AMAN,
            ),
            (
                min(mu["status"]["Aktif Normal"], mu["sisa_masa_studi"]["Menipis"]),
                Output.SEDANG,
            ),
            (
                min(mu["status"]["Aktif Normal"], mu["sisa_masa_studi"]["Kritis"]),
                Output.TINGGI,
            ),
            (
                min(mu["status"]["Aktif Normal"], mu["sisa_masa_studi"]["Habis"]),
                Output.TINGGI,
            ),
            # Cuti Non-Akademik
            (
                min(
                    mu["status"]["Cuti Non-Akademik"], mu["sisa_masa_studi"]["Longgar"]
                ),
                Output.RENDAH,
            ),
            (
                min(
                    mu["status"]["Cuti Non-Akademik"], mu["sisa_masa_studi"]["Menipis"]
                ),
                Output.SEDANG,
            ),
            (
                min(mu["status"]["Cuti Non-Akademik"], mu["sisa_masa_studi"]["Kritis"]),
                Output.TINGGI,
            ),
            (
                min(mu["status"]["Cuti Non-Akademik"], mu["sisa_masa_studi"]["Habis"]),
                Output.TINGGI,
            ),
            # Cuti Akademik
            (
                min(mu["status"]["Cuti Akademik"], mu["sisa_masa_studi"]["Longgar"]),
                Output.SEDANG,
            ),
            (
                min(mu["status"]["Cuti Akademik"], mu["sisa_masa_studi"]["Menipis"]),
                Output.SEDANG,
            ),
            (
                min(mu["status"]["Cuti Akademik"], mu["sisa_masa_studi"]["Kritis"]),
                Output.TINGGI,
            ),
            (
                min(mu["status"]["Cuti Akademik"], mu["sisa_masa_studi"]["Habis"]),
                Output.TINGGI,
            ),
            # Mangkir 1x
            (
                min(mu["status"]["Mangkir 1x"], mu["sisa_masa_studi"]["Longgar"]),
                Output.TINGGI,
            ),
            (
                min(mu["status"]["Mangkir 1x"], mu["sisa_masa_studi"]["Menipis"]),
                Output.TINGGI,
            ),
            (
                min(mu["status"]["Mangkir 1x"], mu["sisa_masa_studi"]["Kritis"]),
                Output.TINGGI,
            ),
            (
                min(mu["status"]["Mangkir 1x"], mu["sisa_masa_studi"]["Habis"]),
                Output.TINGGI,
            ),
            # Mangkir Beruntun
            (
                min(mu["status"]["Mangkir Beruntun"], mu["sisa_masa_studi"]["Longgar"]),
                Output.TINGGI,
            ),
            (
                min(mu["status"]["Mangkir Beruntun"], mu["sisa_masa_studi"]["Menipis"]),
                Output.TINGGI,
            ),
            (
                min(mu["status"]["Mangkir Beruntun"], mu["sisa_masa_studi"]["Kritis"]),
                Output.TINGGI,
            ),
            (
                min(mu["status"]["Mangkir Beruntun"], mu["sisa_masa_studi"]["Habis"]),
                Output.TINGGI,
            ),
        ]
