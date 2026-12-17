#!/usr/bin/env python3
"""Builds Assets/WarsOfTheNomads/Campaign/UI/Resources/KhorasanRelief.bytes.

Source: Mapzen Terrain Tiles on AWS Open Data (terrarium encoding), which combine
SRTM, GMTED2010 and ETOPO1. https://registry.opendata.aws/terrain-tiles/
Colour: NASA Blue Marble Next Generation, from NASA GIBS (public domain imagery).
https://gibs.earthdata.nasa.gov/
Output: int32 width, int32 height, then width*height little-endian int16 metres,
then width*height RGB bytes of ground colour; rows from south to north.
Water cells hold -32768. Standard library only.
"""
import math, os, struct, sys, urllib.request, zlib

LON0, LON1, LAT0, LAT1 = 38.0, 68.0, 29.5, 43.0  # Keep in step with RealmTerrain.cs.
W, H, ZOOM = 350, 196, 5
CACHE = sys.argv[1] if len(sys.argv) > 1 else "/tmp/relief-tiles"
OUT = os.path.join(os.path.dirname(__file__), "..", "Assets", "WarsOfTheNomads", "Campaign", "UI", "Resources", "KhorasanRelief.bytes")

def png_rgb(data):
    assert data[:8] == b"\x89PNG\r\n\x1a\n"
    pos, idat, w = 8, b"", 0
    while pos < len(data):
        n, kind = struct.unpack(">I4s", data[pos:pos + 8]); body = data[pos + 8:pos + 8 + n]; pos += 12 + n
        if kind == b"IHDR":
            w, h, depth, colour, _, _, lace = struct.unpack(">IIBBBBB", body)
            assert depth == 8 and colour in (2, 6) and lace == 0
            bpp = 3 if colour == 2 else 4
        elif kind == b"IDAT": idat += body
    raw, stride, rows, prev = zlib.decompress(idat), w * bpp, [], bytearray(w * bpp)
    for y in range(h):
        f = raw[y * (stride + 1)]; line = bytearray(raw[y * (stride + 1) + 1:(y + 1) * (stride + 1)])
        for i in range(stride):
            a = line[i - bpp] if i >= bpp else 0; b = prev[i]; c = prev[i - bpp] if i >= bpp else 0
            if f == 1: line[i] = (line[i] + a) & 255
            elif f == 2: line[i] = (line[i] + b) & 255
            elif f == 3: line[i] = (line[i] + (a + b) // 2) & 255
            elif f == 4:
                p = a + b - c; pa, pb, pc = abs(p - a), abs(p - b), abs(p - c)
                line[i] = (line[i] + (a if pa <= pb and pa <= pc else b if pb <= pc else c)) & 255
        rows.append(line); prev = line
    return w, bpp, rows

tiles = {}
def tile(x, y):
    if (x, y) not in tiles:
        path = os.path.join(CACHE, f"{ZOOM}-{x}-{y}.png")
        if not os.path.exists(path):
            os.makedirs(CACHE, exist_ok=True)
            urllib.request.urlretrieve(f"https://s3.amazonaws.com/elevation-tiles-prod/terrarium/{ZOOM}/{x}/{y}.png", path)
        tiles[(x, y)] = png_rgb(open(path, "rb").read())
    return tiles[(x, y)]

def metres(lon, lat):
    n = 2 ** ZOOM
    fx = (lon + 180) / 360 * n
    fy = (1 - math.asinh(math.tan(math.radians(lat))) / math.pi) / 2 * n
    w, bpp, rows = tile(int(fx), int(fy))
    px, py = min(w - 1, int((fx % 1) * w)), min(w - 1, int((fy % 1) * w))
    r, g, b = rows[py][px * bpp:px * bpp + 3]
    return r * 256 + g + b / 256 - 32768

def water(lon, lat, h):
    caspian = 46.5 < lon < 55.2 and lat > 36.4 and h <= -26.5
    gulf = lon > 47.3 and lat < 30.8 and h <= 0
    black_sea = lon < 42.2 and lat > 40.8 and h <= 0
    return caspian or gulf or black_sea

out = bytearray(struct.pack("<ii", W, H)); wet = 0; low = 9999; high = -9999
for j in range(H):
    for i in range(W):
        total = 0
        for sy in (.25, .75):
            for sx in (.25, .75):
                total += metres(LON0 + (i + sx - .5) / (W - 1) * (LON1 - LON0), LAT0 + (j + sy - .5) / (H - 1) * (LAT1 - LAT0))
        h = total / 4
        lon, lat = LON0 + i / (W - 1) * (LON1 - LON0), LAT0 + j / (H - 1) * (LAT1 - LAT0)
        if water(lon, lat, h): out += struct.pack("<h", -32768); wet += 1
        else:
            v = max(0, min(32767, round(h))); low = min(low, v); high = max(high, v); out += struct.pack("<h", v)
path = os.path.join(CACHE, f"bluemarble-{W}x{H}.png")
if not os.path.exists(path):
    urllib.request.urlretrieve("https://gibs.earthdata.nasa.gov/wms/epsg4326/best/wms.cgi?SERVICE=WMS&REQUEST=GetMap&VERSION=1.3.0"
        f"&LAYERS=BlueMarble_NextGeneration&STYLES=&CRS=EPSG:4326&BBOX={LAT0},{LON0},{LAT1},{LON1}&WIDTH={W * 2}&HEIGHT={H * 2}&FORMAT=image/png", path)
iw, bpp, rows = png_rgb(open(path, "rb").read())
assert iw == W * 2 and len(rows) == H * 2
for j in range(H):
    top = (H - 1 - j) * 2
    for i in range(W):
        for c in range(3):
            out.append(sum(rows[top + v][(i * 2 + u) * bpp + c] for v in (0, 1) for u in (0, 1)) // 4)
open(OUT, "wb").write(out)
def colour(lon, lat):
    i, j = round((lon - LON0) / (LON1 - LON0) * (W - 1)), round((lat - LAT0) / (LAT1 - LAT0) * (H - 1)); k = 8 + W * H * 2 + (j * W + i) * 3
    return tuple(out[k:k + 3])
for name, lon, lat in [("Hyrcanian forest", 51.5, 36.55), ("Hyrcanian 2", 53.0, 36.5), ("Caucasus", 43.0, 42.3), ("Kavir", 54.5, 34.6), ("Karakum", 60.0, 40.0), ("Mesopotamia", 44.6, 32.5), ("Zagros", 48.0, 33.3), ("Khorasan plain", 58.8, 36.2), ("Merv oasis", 61.9, 37.6), ("Lake Van", 43.0, 38.6), ("Arabian desert", 42.0, 30.5), ("Fergana", 67.0, 40.0)]:
    print(name, colour(lon, lat))
print(f"{W}x{H} cells, {wet} water, land {low}..{high} m, {len(out)} bytes")
for name, lon, lat in [("Baghdad", 44.37, 33.31), ("Rayy", 51.44, 35.59), ("Nishapur", 58.80, 36.21), ("Merv", 62.19, 37.66), ("Damavand", 52.11, 35.95), ("Caspian", 51.0, 39.0), ("Karakum", 60.0, 40.0)]:
    print(name, round(metres(lon, lat)))
