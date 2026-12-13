class MU:
    """Kumpulan fungsi keanggotaan (membership function) untuk logika fuzzy."""

    @staticmethod
    def linear_up(x: float, a: float, b: float) -> float:
        """Representasi kurva linear naik (domain a ke b)."""
        if x <= a:
            return 0.0
        if x >= b:
            return 1.0
        return (x - a) / (b - a)

    @staticmethod
    def linear_down(x: float, a: float, b: float) -> float:
        """Representasi kurva linear turun (domain a ke b)."""
        if x <= a:
            return 1.0
        if x >= b:
            return 0.0
        return (b - x) / (b - a)

    @staticmethod
    def triangle(x: float, a: float, b: float, c: float) -> float:
        """Representasi kurva segitiga (a: batas kiri, b: puncak, c: batas kanan)."""
        if x == b:
            return 1.0
        if x <= a or x >= c:
            return 0.0
        if a < x < b:
            return (x - a) / (b - a)
        return (c - x) / (c - b)

    @staticmethod
    def trapezoid(x: float, a: float, b: float, c: float, d: float) -> float:
        """Representasi kurva trapesium (a: kiri bawah, b: kiri atas, c: kanan atas, d: kanan bawah)."""
        if b <= x <= c:
            return 1.0
        if x <= a or x >= d:
            return 0.0
        if a < x < b:
            return (x - a) / (b - a)
        return (d - x) / (d - c)
