#!/usr/bin/env python3
"""Confere as peças novas com as mesmas regras de ../pecas/prova.py e monta folha.png."""
import json, os, sys
sys.dont_write_bytecode = True
from PIL import Image
from desenha import modulo, AQUI
X = modulo('prova_velha', os.path.dirname(AQUI) + '/pecas/prova.py')
X.A = AQUI; X.J = json.load(open(AQUI + '/pecas.json')); X.PE = X.J['pecas']
X.F = {f: Image.open(f'{AQUI}/{v["arquivo"]}').convert('RGBA') for f, v in X.J['folhas'].items()}
e = X.confere(); X.folha(); sys.exit(bool(e))
