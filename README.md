# Convex Polygon Bounding Box — O(log N)

A recursive Binary Search solution to find the **Bounding Box** of a Convex Polygon in **O(log N)** time — better than the naive O(N) loop approach.

---

## 🧠 Problem

Given a convex polygon represented as an array of N points in **counterclockwise order**, where the first point is always the **leftmost (minX)** point, find:

- `minX` — minimum X coordinate
- `maxX` — maximum X coordinate
- `minY` — minimum Y coordinate
- `maxY` — maximum Y coordinate

**Complexity requirement:** Better than O(N).

---

## 💡 Key Insight

A counterclockwise convex polygon has **unimodal** distributions for both X and Y values — meaning they increase to a peak then decrease (or vice versa). This is exactly the condition needed for **Binary Search**.

```
index:   0 ────────── maxX_indx ────────── N-1
X:       minX ──────► maxX
Y:       ──────► minY             maxY ◄──
```

By finding the index of `maxX` first, the polygon is naturally split into two halves:
- **Left half** `[0 → maxX_indx]` → contains `minY`
- **Right half** `[maxX_indx → N-1]` → contains `maxY`

---

## ⚙️ Algorithm

| Value  | Strategy                                  | Complexity     |
|--------|-------------------------------------------|----------------|
| `minX` | Direct access — `Points[0].X`             | O(1)           |
| `maxX` | Binary Search on full array `[0 → N-1]`   | O(log N)       |
| `minY` | Binary Search on left half `[0 → maxXIdx]`| O(log N/2)     |
| `maxY` | Binary Search on right half `[maxXIdx → N-1]` | O(log N/2) |

**Total Complexity: O(log N)** ✅

---

## 💻 Solution (C#)

```csharp
public static int getMaxX_indx(Point[] Points, int N, int left, int right)
{
    if (left == right) return left;
    int mid = (left + right) / 2;
    if (Points[mid].X < Points[(mid + 1) % N].X)
        return getMaxX_indx(Points, N, mid + 1, right);
    else
        return getMaxX_indx(Points, N, left, mid);
}

public static int getMinY_indx(Point[] Points, int N, int left, int right)
{
    if (left == right) return left;
    int mid = (left + right) / 2;
    if (Points[mid].Y > Points[(mid + 1) % N].Y)
        return getMinY_indx(Points, N, mid + 1, right);
    else
        return getMinY_indx(Points, N, left, mid);
}

public static int getMaxY_indx(Point[] Points, int N, int left, int right)
{
    if (left == right)
    {
        if (Points[0].Y > Points[left].Y) return 0;
        return left;
    }
    int mid = (left + right) / 2;
    if (Points[mid].Y < Points[(mid + 1) % N].Y)
        return getMaxY_indx(Points, N, mid + 1, right);
    else
        return getMaxY_indx(Points, N, left, mid);
}

public static BoundingBox RequiredFunction(Point[] Points, int N)
{
    BoundingBox box = new BoundingBox();
    box.minX = Points[0].X;
    int maxX_indx = getMaxX_indx(Points, N, 0, N - 1);
    box.maxX = Points[maxX_indx].X;
    box.minY = Points[getMinY_indx(Points, N, 0, maxX_indx)].Y;
    box.maxY = Points[getMaxY_indx(Points, N, maxX_indx, N - 1)].Y;
    return box;
}
```

---

## ✅ Test Results

| Test Type   | Cases | Passed | Score  |
|-------------|-------|--------|--------|
| Trial Cases | 2     | 2      | 100%   |
| Easy Cases  | 5     | 5      | 100%   |
| Hard Cases  | 1     | 1      | 100%   |

Tested with N up to **546,533 points** — all passed within the 5ms time limit.

---

## 🛠️ Language & Tools

- **Language:** C#
- **Technique:** Recursive Binary Search
- **Concept:** Unimodal property of convex polygons

---

## 👤 Author

**Jo** — Computer Science Student, Ain Shams University
