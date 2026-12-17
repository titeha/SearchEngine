import csv, re
def to_ns(s):
    m = re.match(r'([\d.,]+)\s*(ns|μs|us|ms|s)', s.strip())
    v = float(m.group(1).replace(',', ''))
    return v * {'ns':1, 'μs':1e3, 'us':1e3, 'ms':1e6, 's':1e9}[m.group(2)]
def load(p):
    return list(csv.DictReader(open(p, encoding='utf-8-sig'), delimiter=';'))

print("=== FUZZYSEARCH (20 слов) S8 -> S9/S10: NearSearch ===")
b = {(r['ItemCount'], r['Location'], r['AcceptableCountMisprint'], r['Query']): (to_ns(r['Mean']), r['Allocated']) for r in load('after-s8/SearchEngine.Benchmarks.FuzzySearchBenchmarks-report.csv') if r['Method']=='NearSearch'}
a = {(r['ItemCount'], r['Location'], r['AcceptableCountMisprint'], r['Query']): (to_ns(r['Mean']), r['Allocated']) for r in load('after-s9s10/SearchEngine.Benchmarks.FuzzySearchBenchmarks-report.csv') if r['Method']=='NearSearch'}
for n in ['1000','10000','100000']:
    for loc in ['BeginWord','InWord']:
        for k in ['1','2']:
            for q in ['договра','согласование договра']:
                key=(n,loc,k,q); (x,xa),(y,ya)=b[key],a[key]
                print(f"N={n:>6} {loc:<9} k={k} {q:<22} {x/1e3:>7.1f} -> {y/1e3:>7.1f} us  x{x/y:>4.2f}  {xa} -> {ya}")
print("\n=== FUZZYSEARCH ExactSearch (baseline метод) S8 -> S9/S10 ===")
b = {(r['ItemCount'], r['Location'], r['AcceptableCountMisprint'], r['Query']): to_ns(r['Mean']) for r in load('after-s8/SearchEngine.Benchmarks.FuzzySearchBenchmarks-report.csv') if r['Method']=='ExactSearch'}
a = {(r['ItemCount'], r['Location'], r['AcceptableCountMisprint'], r['Query']): to_ns(r['Mean']) for r in load('after-s9s10/SearchEngine.Benchmarks.FuzzySearchBenchmarks-report.csv') if r['Method']=='ExactSearch'}
for n in ['1000','100000']:
    for q in ['договра','согласование договра']:
        key=(n,'BeginWord','1',q); x,y=b[key],a[key]
        print(f"N={n:>6} {q:<22} {x/1e3:>7.1f} -> {y/1e3:>7.1f} us  x{x/y:>4.2f}")
print("\n=== UNIQUE TERMS FuzzySearch S8 -> S9/S10 (регресс-контроль) ===")
b = {(r['UniqueTermCount'], r['Location'], r['AcceptableCountMisprint']): to_ns(r['Mean']) for r in load('after-s8/SearchEngine.Benchmarks.UniqueTermsFuzzySearchBenchmarks-report.csv') if r['Method']=='FuzzySearch'}
a = {(r['UniqueTermCount'], r['Location'], r['AcceptableCountMisprint']): to_ns(r['Mean']) for r in load('after-s9s10/SearchEngine.Benchmarks.UniqueTermsFuzzySearchBenchmarks-report.csv') if r['Method']=='FuzzySearch'}
for n in ['1000','10000','100000']:
    for loc in ['BeginWord','InWord']:
        for k in ['1','2']:
            key=(n,loc,k); x,y=b[key],a[key]
            print(f"N={n:>6} {loc:<9} k={k}  {x/1e3:>8.1f} -> {y/1e3:>8.1f} us  x{x/y:>4.2f}")
