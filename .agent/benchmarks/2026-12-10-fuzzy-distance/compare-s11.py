import csv, re, statistics
def to_ns(s):
    m = re.match(r'([\d.,]+)\s*(ns|μs|us|ms|s)', s.strip())
    v = float(m.group(1).replace(',', ''))
    return v * {'ns':1, 'μs':1e3, 'us':1e3, 'ms':1e6, 's':1e9}[m.group(2)]
def load(p):
    return list(csv.DictReader(open(p, encoding='utf-8-sig'), delimiter=';'))
for cls, keyfields in [('FuzzySearchBenchmarks', ['ItemCount','Location','AcceptableCountMisprint','Query']), ('UniqueTermsFuzzySearchBenchmarks', ['UniqueTermCount','Location','AcceptableCountMisprint'])]:
    b = {(tuple(r[f] for f in keyfields), r['Method']): to_ns(r['Mean']) for r in load(f'after-s9s10/SearchEngine.Benchmarks.{cls}-report.csv')}
    a = {(tuple(r[f] for f in keyfields), r['Method']): to_ns(r['Mean']) for r in load(f'after-s11/SearchEngine.Benchmarks.{cls}-report.csv')}
    ratios = [b[k]/a[k] for k in b]
    worst = min(ratios); best = max(ratios)
    print(f"{cls}: {len(ratios)} кейсов, медиана x{statistics.median(ratios):.2f}, мин x{worst:.2f}, макс x{best:.2f}")
    for k in b:
        r = b[k]/a[k]
        if r < 0.93 or r > 1.07:
            print(f"  заметно: {k} {b[k]/1e3:.1f} -> {a[k]/1e3:.1f} us  x{r:.2f}")
