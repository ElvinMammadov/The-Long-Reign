using System.Collections.Generic;
using UnityEngine;

namespace WarsOfTheNomads
{
    // Who held what on about 1 May 1035 (AH 426), before the Seljuks crossed into Khurasan.
    // Each realm is a list of towns it held; the map gives every point of land to the realm
    // of the nearest listed town. That is an approximation: these states had no surveyed
    // frontiers. Sources, rulers and confidence for every entry are in docs/realms-1035.md.
    internal sealed class Realm
    {
        public readonly string Name; public readonly Color32 Tint; public readonly float Lon, Lat; public readonly bool Claimed;
        public Realm(string name, uint rgb, float lon, float lat, bool claimed = true)
        { Name = name; Tint = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255); Lon = lon; Lat = lat; Claimed = claimed; }
    }

    internal static class Realms1035
    {
        public static readonly Realm[] All;
        public static readonly (float lon, float lat, int realm)[] Holdings;

        static Realms1035()
        {
            var realms = new List<Realm>(); var holdings = new List<(float, float, int)>();
            // Coordinates come in pairs: longitude east, latitude north, rounded modern positions of the sites.
            void Add(string name, uint rgb, float lon, float lat, params float[] towns)
            {
                realms.Add(new Realm(name, rgb, lon, lat));
                for (int i = 0; i < towns.Length; i += 2) holdings.Add((towns[i], towns[i + 1], realms.Count - 1));
            }
            void Unruled(string name, float lon, float lat, params float[] points)
            {
                realms.Add(new Realm(name, 0, lon, lat, false));
                for (int i = 0; i < points.Length; i += 2) holdings.Add((points[i], points[i + 1], realms.Count - 1));
            }

            // Mas'ud I. Direct rule in Khurasan; Rayy and occupied Isfahan under a governor;
            // Sistan, Ghur and Chaghaniyan as vassals. Nasa, Farava and Dihistan until late August 1035.
            Add("GHAZNAVID SULTANATE", 0x5f9460, 60.6f, 35.2f,
                58.80f, 36.21f, 59.57f, 36.45f, 61.16f, 36.54f, 62.19f, 37.66f, 59.40f, 37.40f, 58.20f, 37.98f, 56.28f, 39.00f, 54.25f, 38.27f,
                62.20f, 34.35f, 66.90f, 36.76f, 64.36f, 31.50f, 67.27f, 37.22f, 63.30f, 35.60f, 63.57f, 39.09f, 57.68f, 36.21f, 56.93f, 33.60f,
                59.18f, 33.73f, 54.34f, 36.17f, 53.39f, 35.57f, 51.44f, 35.59f, 50.00f, 36.27f, 51.67f, 32.65f, 61.86f, 30.96f, 64.50f, 34.40f, 67.90f, 38.27f);
            // In revolt since 1034 under Harun b. Altuntash.
            Add("KHWARAZM", 0xa678ad, 60.2f, 41.9f, 59.15f, 42.32f, 60.75f, 41.69f, 61.07f, 41.32f, 60.36f, 41.38f);
            // 'Ali-Tegin's sons, in Bukhara and Samarkand; nothing held south of the Oxus.
            Add("QARAKHANIDS", 0x6f7fc0, 65.8f, 40.4f, 64.42f, 39.77f, 66.97f, 39.65f, 66.83f, 39.05f, 65.80f, 38.86f, 65.69f, 40.56f, 67.84f, 40.12f);
            // Gurgan and Tabaristan, tributary to the Ghaznavids.
            Add("ZIYARIDS", 0x3f9a8c, 53.9f, 36.75f, 55.17f, 37.25f, 54.43f, 36.84f, 53.06f, 36.56f, 52.35f, 36.47f);
            // Jalal al-Dawla: little more than Baghdad and Wasit.
            Add("BUYIDS OF IRAQ", 0xc98a55, 45.4f, 32.9f, 44.37f, 33.31f, 46.30f, 32.19f);
            // Abu Kalijar: Fars, Khuzistan, Basra and Kerman.
            Add("BUYIDS OF FARS", 0xcf6a4c, 52.2f, 30.5f, 52.54f, 29.61f, 52.90f, 29.98f, 48.68f, 31.32f, 48.85f, 32.05f, 47.78f, 30.50f, 50.30f, 30.65f, 57.08f, 30.28f, 56.56f, 30.81f);
            // 'Ala' al-Dawla Muhammad, driven from Isfahan; Hamadan and Nihavand contested with the Ghaznavids.
            Add("KAKUYIDS", 0xd9b23f, 48.9f, 33.9f, 54.37f, 31.90f, 48.36f, 33.49f, 48.51f, 34.80f, 48.37f, 34.19f);
            Add("ANNAZIDS", 0x8a9a46, 45.6f, 34.8f, 45.87f, 34.47f, 44.45f, 35.14f, 45.80f, 35.30f, 45.55f, 33.75f);
            // Hasanwayhid remnant and other Kurdish lords at Kermanshah and Dinavar.
            Add("KURDISH LORDS", 0x9c8c6a, 47.2f, 34.45f, 47.07f, 34.31f, 47.40f, 34.58f);
            Add("MAZYADIDS", 0xb89a7a, 44.5f, 32.45f, 44.43f, 32.47f, 44.60f, 32.60f);
            Add("UQAYLIDS", 0x4f9fb0, 42.6f, 35.6f, 43.13f, 36.34f, 41.22f, 37.07f, 41.87f, 36.32f, 43.68f, 34.60f, 43.72f, 33.38f);
            Add("MARWANIDS", 0xb0705a, 41.0f, 37.75f, 40.21f, 37.91f, 41.01f, 38.14f, 41.41f, 37.71f, 42.19f, 37.33f, 42.48f, 38.75f);
            Add("NUMAYRIDS", 0xc7a35f, 39.0f, 36.4f, 39.03f, 36.86f, 39.01f, 35.95f, 38.42f, 36.98f);
            // Michael IV. Vaspurakan since 1021, Edessa since 1031.
            Add("BYZANTINE EMPIRE", 0x8a5aa0, 40.3f, 39.5f, 39.72f, 41.00f, 41.27f, 39.90f, 42.54f, 39.14f, 43.38f, 38.50f, 43.36f, 39.03f, 43.77f, 38.99f,
                38.31f, 38.35f, 38.79f, 37.16f, 39.49f, 39.75f, 40.20f, 40.26f, 41.99f, 40.55f);
            // Ani, with Kars, Tashir-Dzoraget and Syunik.
            Add("ARMENIAN KINGDOMS", 0xb85c6c, 44.3f, 40.55f, 43.57f, 40.51f, 43.10f, 40.60f, 44.43f, 41.00f, 46.40f, 39.20f);
            // Bagrat IV at Kutaisi, without Tbilisi or Kakheti.
            Add("GEORGIA", 0x5c8fc4, 42.9f, 42.2f, 42.70f, 42.27f, 44.10f, 41.98f, 42.98f, 41.64f, 41.00f, 43.00f);
            Add("TBILISI", 0x9aa24f, 44.8f, 41.62f, 44.80f, 41.70f);
            Add("KAKHETI", 0x7fae7a, 45.9f, 41.75f, 45.47f, 41.92f, 46.30f, 41.45f);
            // Ganja, and the cadet line at Dvin.
            Add("SHADDADIDS", 0xc08a3e, 46.6f, 40.45f, 46.36f, 40.68f, 46.02f, 40.83f, 47.13f, 40.37f, 44.58f, 40.00f);
            Add("SHIRVAN", 0x4aa39a, 48.6f, 40.35f, 48.64f, 40.63f, 47.60f, 39.77f, 49.87f, 40.40f);
            Add("DERBENT", 0xa5879f, 48.2f, 41.85f, 48.29f, 42.06f);
            // Wahsudan b. Mamlan at Tabriz, with Oghuz auxiliaries since 1029.
            Add("RAWADIDS", 0xcc7a52, 46.9f, 38.1f, 46.29f, 38.08f, 46.24f, 37.39f, 48.29f, 38.25f, 44.95f, 38.55f, 44.77f, 38.20f);
            Add("HADHBANI KURDS", 0x8f9f6a, 45.1f, 37.3f, 45.07f, 37.55f, 45.10f, 37.04f);
            // Tarum, tributary to the Ghaznavids.
            Add("SALLARIDS", 0x7d8fb5, 48.95f, 36.75f, 48.90f, 36.50f, 49.00f, 36.80f);

            // Land no state ruled: nomad steppe and desert. Left untinted.
            Unruled("TURKMEN AND OGHUZ STEPPE", 56.2f, 41.2f, 54.5f, 39.7f, 57.5f, 40.4f, 55.5f, 41.5f, 56.0f, 42.6f, 53.0f, 42.5f);
            Unruled("KARAKUM", 60.3f, 39.9f, 60.0f, 39.9f, 61.6f, 40.3f, 59.0f, 39.3f);
            Unruled("KIPCHAK STEPPE", 64.5f, 42.4f, 63.0f, 42.3f, 65.5f, 42.5f, 67.5f, 42.3f);
            Unruled("GREAT KAVIR", 54.8f, 34.3f, 54.5f, 34.4f, 56.0f, 34.0f, 53.2f, 34.2f);
            Unruled("LUT", 58.6f, 31.6f, 58.6f, 31.3f, 59.3f, 30.3f, 58.4f, 32.4f);
            Unruled("SYRIAN DESERT", 40.6f, 32.4f, 41.0f, 31.0f, 39.5f, 32.5f, 42.5f, 30.3f, 39.2f, 34.0f, 41.5f, 33.0f);

            All = realms.ToArray(); Holdings = holdings.ToArray();
        }
    }
}
