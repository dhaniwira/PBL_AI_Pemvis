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
        active = []

        # A13-A18: IPS Kurang selalu TINGGI
        alpha = min(
            mu["ips"]["Kurang"],
            mu["kualitas_nilai"]["Bersih"],
            mu["pengulangan"]["Normal"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["ips"]["Kurang"],
            mu["kualitas_nilai"]["Bersih"],
            mu["pengulangan"]["Mengulang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["ips"]["Kurang"],
            mu["kualitas_nilai"]["Toleransi"],
            mu["pengulangan"]["Normal"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["ips"]["Kurang"],
            mu["kualitas_nilai"]["Toleransi"],
            mu["pengulangan"]["Mengulang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["ips"]["Kurang"],
            mu["kualitas_nilai"]["Tidak Lulus"],
            mu["pengulangan"]["Normal"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["ips"]["Kurang"],
            mu["kualitas_nilai"]["Tidak Lulus"],
            mu["pengulangan"]["Mengulang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        # A7-A12: IPS Cukup
        alpha = min(
            mu["ips"]["Cukup"],
            mu["kualitas_nilai"]["Bersih"],
            mu["pengulangan"]["Normal"],
        )
        if alpha > 0:
            active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["ips"]["Cukup"],
            mu["kualitas_nilai"]["Bersih"],
            mu["pengulangan"]["Mengulang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        # A9: penalti memisahkan RENDAH dan SEDANG
        alpha = min(
            mu["ips"]["Cukup"],
            mu["kualitas_nilai"]["Toleransi"],
            mu["pengulangan"]["Normal"],
        )
        if alpha > 0:
            if values["kualitas_nilai"] >= 2:
                active.append((alpha, Output.SEDANG))
            else:
                active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["ips"]["Cukup"],
            mu["kualitas_nilai"]["Toleransi"],
            mu["pengulangan"]["Mengulang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["ips"]["Cukup"],
            mu["kualitas_nilai"]["Tidak Lulus"],
            mu["pengulangan"]["Normal"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["ips"]["Cukup"],
            mu["kualitas_nilai"]["Tidak Lulus"],
            mu["pengulangan"]["Mengulang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        # A1-A6: IPS Baik
        alpha = min(
            mu["ips"]["Baik"],
            mu["kualitas_nilai"]["Bersih"],
            mu["pengulangan"]["Normal"],
        )
        if alpha > 0:
            active.append((alpha, Output.AMAN))
        alpha = min(
            mu["ips"]["Baik"],
            mu["kualitas_nilai"]["Bersih"],
            mu["pengulangan"]["Mengulang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["ips"]["Baik"],
            mu["kualitas_nilai"]["Toleransi"],
            mu["pengulangan"]["Normal"],
        )
        if alpha > 0:
            active.append((alpha, Output.RENDAH))
        alpha = min(
            mu["ips"]["Baik"],
            mu["kualitas_nilai"]["Toleransi"],
            mu["pengulangan"]["Mengulang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["ips"]["Baik"],
            mu["kualitas_nilai"]["Tidak Lulus"],
            mu["pengulangan"]["Normal"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))
        alpha = min(
            mu["ips"]["Baik"],
            mu["kualitas_nilai"]["Tidak Lulus"],
            mu["pengulangan"]["Mengulang"],
        )
        if alpha > 0:
            active.append((alpha, Output.TINGGI))

        return active
