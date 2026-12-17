import csv, re
def to_ns(s):
    m = re.match(r'([\d.,]+)\s*(ns|μs|us|ms|s)', s.strip())
    v = float(m.group(1).replace(',', ''))
    return v * {'ns':1, 'μs':1e3, 'us':1e3, 'ms':1e6, 's':1e9}[m.group(2)]
def load(p):
    return list(csv.DictReader(open(p, encoding='utf-8-sig'), delimiter=';'))

print("=== UNIQUE TERMS FuzzySearch: S6 -> S8 (мкс) ===")
b = {(r['UniqueTermCount'], r['Location'], r['AcceptableCountMisprint']): (to_ns(r['Mean']), r['Allocated']) for r in load('after-s6/SearchEngine.Benchmarks.UniqueTermsFuzzySearchBenchmarks-report.csv') if r['Method']=='FuzzySearch'}
a = {(r['UniqueTermCount'], r['Location'], r['AcceptableCountMisprint']): (to_ns(r['Mean']), r['Allocated']) for r in load('after-s8/SearchEngine.Benchmarks.UniqueTermsFuzzySearchBenchmarks-report.csv') if r['Method']=='FuzzySearch'}
for n in ['1000','10000','100000']:
    for loc in ['BeginWord','InWord']:
        for k in ['1','2']:
            key=(n,loc,k); (x,xa),(y,ya)=b[key],a[key]
            print(f"N={n:>6} {loc:<9} k={k}  {x/1e3:>8.1f} -> {y/1e3:>8.1f} us  x{x/y:>4.2f}  alloc {xa} -> {ya}")

print("\n=== FUZZYSEARCH (20 слов): baseline -> S8 (мкс), суммарно ===")
b = {(r['ItemCount'], r['Location'], r['AcceptableCountMisprint'], r['Query']): to_ns(r['Mean']) for r in load('SearchEngine.Benchmarks.FuzzySearchBenchmarks-report.csv') if r['Method']=='NearSearch'}
a = {(r['ItemCount'], r['Location'], r['AcceptableCountMisprint'], r['Query']): to_ns(r['Mean']) for r in load('after-s8/SearchEngine.Benchmarks.FuzzySearchBenchmarks-report.csv') if r['Method']=='NearSearch'}
for n in ['1000','10000','100000']:
    for loc in ['BeginWord','InWord']:
        for k in ['1','2']:
            for q in ['договра','согласование договра']:
                key=(n,loc,k,q); x,y=b[key],a[key]
                print(f"N={n:>6} {loc:<9} k={k} {q:<22} {x/1e3:>8.1f} -> {y/1e3:>8.1f} us  x{x/y:>4.2f}")
