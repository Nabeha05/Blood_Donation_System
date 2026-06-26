"""
Donor Matcher - Optimization Layer
Args: blood_group  city
"""
import sys
import json
import pyodbc

COMPATIBILITY = {
    'A+':  ['A+','A-','O+','O-'],
    'A-':  ['A-','O-'],
    'B+':  ['B+','B-','O+','O-'],
    'B-':  ['B-','O-'],
    'AB+': ['A+','A-','B+','B-','AB+','AB-','O+','O-'],
    'AB-': ['A-','B-','AB-','O-'],
    'O+':  ['O+','O-'],
    'O-':  ['O-'],
}

CONN_STR = (
    r"DRIVER={ODBC Driver 17 for SQL Server};"
    r"SERVER=.\SQLEXPRESS;"
    r"DATABASE=BloodDonationDB;"
    r"Trusted_Connection=yes;"
)

_cache = {}

def fetch_donors(blood_group, city):
    key = f"{blood_group}|{city}"
    if key in _cache:
        return _cache[key]

    compatible = COMPATIBILITY.get(blood_group, [blood_group])
    placeholders = ",".join("?" for _ in compatible)
    sql = f"""
        SELECT DonorID, Name, BloodGroup, City, Phone, LastDonationDate
        FROM Donors
        WHERE Availability = 1 AND City = ?
          AND BloodGroup IN ({placeholders})
    """
    params = [city] + compatible

    try:
        conn = pyodbc.connect(CONN_STR)
        cur = conn.cursor()
        cur.execute(sql, params)
        rows = cur.fetchall()
        conn.close()
    except Exception as e:
        return {"error": str(e)}

    donors = []
    for r in rows:
        donors.append({
            "DonorID": r[0],
            "Name": r[1],
            "BloodGroup": r[2],
            "City": r[3],
            "Phone": r[4],
            "LastDonationDate": str(r[5]) if r[5] else None,
        })
    _cache[key] = donors
    return donors

def score(donor, requested_blood):
    return 0 if donor["BloodGroup"] == requested_blood else 5

def main():
    if len(sys.argv) < 3:
        print(json.dumps({"error": "Usage: <blood> <city>"}))
        return
    blood, city = sys.argv[1], sys.argv[2]
    donors = fetch_donors(blood, city)
    if isinstance(donors, dict) and "error" in donors:
        print(json.dumps(donors))
        return
    donors.sort(key=lambda d: score(d, blood))
    print(json.dumps(donors[:10], indent=2))

if __name__ == "__main__":
    main()