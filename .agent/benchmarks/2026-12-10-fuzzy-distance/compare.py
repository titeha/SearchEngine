import csv, re
def to_ns(s):
    m = re.match(r'([\d.,]+)\s*(ns|μs|us|ms|s)', s.strip())
    v = float(m.group(1).replace(',', ''))
    return v * {'ns':1, 'μs':1e3, 'us':1e3, 'ms':1e6, 's':1e9}[m.group(2)]
def load(p):
    return list(csv.DictReader(open(p, encoding='utf-8-sig'), delimiter=';'))

print("=== LEVENSHTEIN: до -> после (нс), ускорение ===")
b = {(r['Length'], r['Scenario'], r['Method']): to_ns(r['Mean']) for r in load('SearchEngine.Benchmarks.LevenshteinBenchmarks-report.csv')}
a = {(r['Length'], r['Scenario'], r['Method']): to_ns(r['Mean']) for r in load('after/SearchEngine.Benchmarks.LevenshteinBenchmarks-report.csv')}
for ln in ['4','8','16','32','48']:
    for sc in ['ReplaceOne','InsertOne','DeleteOne','TransposeNearEnd','Different']:
        for m in ['FullDistance','BoundedDistanceMax1','BoundedDistanceMax2']:
            k=(ln,sc,m); x,y=b[k],a[k]
            print(f"L={ln:>2} {sc:<17} {m:<20} {x:>9.0f} -> {y:>8.0f}  x{x/y:>5.1f}")
print("\n=== UNIQUE TERMS FuzzySearch: до -> после (мкс) ===")
b = {(r['UniqueTermCount'], r['Location'], r['AcceptableCountMisprint'], r['Method']): to_ns(r['Mean']) for r in load('SearchEngine.Benchmarks.UniqueTermsFuzzySearchBenchmarks-report.csv')}
a = {(r['UniqueTermCount'], r['Location'], r['AcceptableCountMisprint'], r['Method']): to_ns(r['Mean']) for r in load('after/SearchEngine.Benchmarks.UniqueTermsFuzzySearchBenchmarks-report.csv')}
for n in ['1000','10000','100000']:
    for loc in ['BeginWord','InWord']:
        for k in ['1','2']:
            key=(n,loc,k,'FuzzySearch'); x,y=b[key],a[key]
            print(f"N={n:>6} {loc:<9} k={k}  {x/1e3:>9.1f} -> {y/1e3:>8.1f} us  x{x/y:>5.1f}")
