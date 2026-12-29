import json,sys
f=sys.argv[1];n=int(sys.argv[2]);lim=int(sys.argv[3])
out=[]
for l in open(f):
    try:d=json.loads(l)
    except: continue
    m=d.get('message') or {}
    c=m.get('content')
    t=(d.get('timestamp') or '')[11:19]
    if isinstance(c,str): out.append((t,m.get('role'),c))
    elif c:
        for b in c:
            if b.get('type')=='text': out.append((t,m.get('role'),b['text']))
            elif b.get('type')=='tool_use': out.append((t,'TOOL '+b['name'],json.dumps(b['input'],ensure_ascii=False)))
            elif b.get('type')=='tool_result': out.append((t,'RES',json.dumps(b.get('content'),ensure_ascii=False)[:300]))
for t,r,c in out[-n:]: print(f'[{t}] {r}: {c[:lim]}\n')
