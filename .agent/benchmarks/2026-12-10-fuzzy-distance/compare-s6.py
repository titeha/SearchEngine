import csv, re
def to_ns(s):
    m = re.match(r'([\d.,]+)\s*(ns|μs|us|ms|s)', s.strip())
    v = float(m.group(1).replace(',', ''))
    return v * {'ns':1, 'μs':1e3, 'us':1e3, 'ms':1e6, 's':1e9}[m.group(2)]
def load(p):
    return list(csv.DictReader(open(p, encoding='utf-8-sig'), delimiter=';'))
b = {(r['Length'], r['Scenario'], r['Method']): to_ns(r['Mean']) for r in load('after/SearchEngine.Benchmarks.LevenshteinBenchmarks-report.csv')}
a = {(r['Length'], r['Scenario'], r['Method']): to_ns(r['Mean']) for r in load('after-s6/SearchEngine.Benchmarks.LevenshteinBenchmarks-report.csv')}
print("=== LEVENSHTEIN S2 -> S6 (нс) ===")
import statistics
ratios=[]
for ln in ['4','8','16','32','48']:
    for sc in ['ReplaceOne','InsertOne','DeleteOne','TransposeNearEnd','Different']:
        for m in ['FullDistance','BoundedDistanceMax1','BoundedDistanceMax2']:
            k=(ln,sc,m); x,y=b[k],a[k]; ratios.append(x/y)
            if sc in ('ReplaceOne','Different') and m in ('FullDistance','BoundedDistanceMax1'):
                print(f"L={ln:>2} {sc:<12} {m:<20} {x:>8.0f} -> {y:>7.0f}  x{x/y:>4.2f}")
print(f"медианное ускорение по всем 75 кейсам: x{statistics.median(ratios):.2f}, мин x{min(ratios):.2f}, макс x{max(ratios):.2f}")
b = {(r['UniqueTermCount'], r['Location'], r['AcceptableCountMisprint']): to_ns(r['Mean']) for r in load('after/SearchEngine.Benchmarks.UniqueTermsFuzzySearchBenchmarks-report.csv') if r['Method']=='FuzzySearch'}
a = {(r['UniqueTermCount'], r['Location'], r['AcceptableCountMisprint']): to_ns(r['Mean']) for r in load('after-s6/SearchEngine.Benchmarks.UniqueTermsFuzzySearchBenchmarks-report.csv') if r['Method']=='FuzzySearch'}
print("\n=== UNIQUE TERMS FuzzySearch S2 -> S6 (мкс) ===")
for n in ['1000','10000','100000']:
    for loc in ['BeginWord','InWord']:
        for k in ['1','2']:
            key=(n,loc,k); x,y=b[key],a[key]
            print(f"N={n:>6} {loc:<9} k={k}  {x/1e3:>8.1f} -> {y/1e3:>8.1f}  x{x/y:>4.2f}")
