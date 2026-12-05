from __future__ import annotations

from typing import ClassVar

from inference.membership import MembershipFunction
from inference.subsystem import FuzzySets, Output, Subsystem

SETS: FuzzySets = {
    "ips": {
        "Kurang": (MembershipFunction.linear_down, (1.8, 2.0)),
        "Cukup": (MembershipFunction.trapezoid, (1.8, 2.0, 2.8, 3.0)),
        "Baik": (MembershipFunction.linear_up, (2.8, 3.0)),
    },
    "kualitas_nilai": {
        "Bersih": (MembershipFunction.linear_down, (0.5, 1.0)),
        "Toleransi": (MembershipFunction.trapezoid, (0.5, 1.0, 2.0, 2.5)),
        "Tidak Lulus": (MembershipFunction.linear_up, (2.0, 3.0)),
    },
    "pengulangan": {
        "Normal": (MembershipFunction.singleton, (0.0,)),
        "Mengulang": (MembershipFunction.singleton, (1.0,)),
    },
}


class Akademik(Subsystem):
    sets: ClassVar[FuzzySets] = SETS

    def values(self) -> dict[str, float] | None:
        if self.fitur["ips"] is None:
            return None
        return {
            "ips": self.fitur["ips"],
            "kualitas_nilai": self.fitur["penalti"],
            "pengulangan": 1.0 if self.fitur["mengulang"] else 0.0,
        }

    def rules(self, mu, values):
        toleransi = min(
            mu["ips"]["Cukup"],
            mu["kualitas_nilai"]["Toleransi"],
            mu["pengulangan"]["Normal"],
        )
        penalti_dua = 1.0 if values["kualitas_nilai"] >= 2 else 0.0
        return [
            # IPS Kurang selalu TINGGI
            (
                min(
                    mu["ips"]["Kurang"],
                    mu["kualitas_nilai"]["Bersih"],
                    mu["pengulangan"]["Normal"],
                ),
                Output.TINGGI,
            ),
            (
                min(
                    mu["ips"]["Kurang"],
                    mu["kualitas_nilai"]["Bersih"],
                    mu["pengulangan"]["Mengulang"],
                ),
                Output.TINGGI,
            ),
            (
                min(
                    mu["ips"]["Kurang"],
                    mu["kualitas_nilai"]["Toleransi"],
                    mu["pengulangan"]["Normal"],
                ),
                Output.TINGGI,
            ),
            (
                min(
                    mu["ips"]["Kurang"],
                    mu["kualitas_nilai"]["Toleransi"],
                    mu["pengulangan"]["Mengulang"],
                ),
                Output.TINGGI,
            ),
            (
                min(
                    mu["ips"]["Kurang"],
                    mu["kualitas_nilai"]["Tidak Lulus"],
                    mu["pengulangan"]["Normal"],
                ),
                Output.TINGGI,
            ),
            (
                min(
                    mu["ips"]["Kurang"],
                    mu["kualitas_nilai"]["Tidak Lulus"],
                    mu["pengulangan"]["Mengulang"],
                ),
                Output.TINGGI,
            ),
            # IPS Cukup
            (
                min(
                    mu["ips"]["Cukup"],
                    mu["kualitas_nilai"]["Bersih"],
                    mu["pengulangan"]["Normal"],
                ),
                Output.RENDAH,
            ),
            (
                min(
                    mu["ips"]["Cukup"],
                    mu["kualitas_nilai"]["Bersih"],
                    mu["pengulangan"]["Mengulang"],
                ),
                Output.TINGGI,
            ),
            (min(toleransi, penalti_dua), Output.SEDANG),
            (min(toleransi, 1.0 - penalti_dua), Output.RENDAH),
            (
                min(
                    mu["ips"]["Cukup"],
                    mu["kualitas_nilai"]["Toleransi"],
                    mu["pengulangan"]["Mengulang"],
                ),
                Output.TINGGI,
            ),
            (
                min(
                    mu["ips"]["Cukup"],
                    mu["kualitas_nilai"]["Tidak Lulus"],
                    mu["pengulangan"]["Normal"],
                ),
                Output.TINGGI,
            ),
            (
                min(
                    mu["ips"]["Cukup"],
                    mu["kualitas_nilai"]["Tidak Lulus"],
                    mu["pengulangan"]["Mengulang"],
                ),
                Output.TINGGI,
            ),
            # IPS Baik
            (
                min(
                    mu["ips"]["Baik"],
                    mu["kualitas_nilai"]["Bersih"],
                    mu["pengulangan"]["Normal"],
                ),
                Output.AMAN,
            ),
            (
                min(
                    mu["ips"]["Baik"],
                    mu["kualitas_nilai"]["Bersih"],
                    mu["pengulangan"]["Mengulang"],
                ),
                Output.TINGGI,
            ),
            (
                min(
                    mu["ips"]["Baik"],
                    mu["kualitas_nilai"]["Toleransi"],
                    mu["pengulangan"]["Normal"],
                ),
                Output.RENDAH,
            ),
            (
                min(
                    mu["ips"]["Baik"],
                    mu["kualitas_nilai"]["Toleransi"],
                    mu["pengulangan"]["Mengulang"],
                ),
                Output.TINGGI,
            ),
            (
                min(
                    mu["ips"]["Baik"],
                    mu["kualitas_nilai"]["Tidak Lulus"],
                    mu["pengulangan"]["Normal"],
                ),
                Output.TINGGI,
            ),
            (
                min(
                    mu["ips"]["Baik"],
                    mu["kualitas_nilai"]["Tidak Lulus"],
                    mu["pengulangan"]["Mengulang"],
                ),
                Output.TINGGI,
            ),
        ]
