#!/usr/bin/env python3
"""Escreve FogoEmMaterial.shadergraph a partir do modelo básico de interface que vem com a Unity:
   o fogo lê a faixa de oito quadros pelo relógio da placa.   python3 faz_grafo.py <UITKBasicTemplate.shadergraph> <saida>"""
import json, sys, uuid
t = open(sys.argv[1]).read(); d = json.JSONDecoder(); i = 0; o = []
while i < len(t):
    while i < len(t) and t[i].isspace(): i += 1
    if i < len(t): x, i = d.raw_decode(t, i); o.append(x)
por = {x['m_ObjectId']: x for x in o}; g = o[0]
fora = [x for x in o if x['m_Type'].split('.')[-1] in ('RenderTypeBranchNode', 'MultiplyNode', 'ColorNode', 'DefaultSolidNode')]
sai = {f['m_ObjectId'] for f in fora} | {s['m_Id'] for f in fora for s in f['m_Slots']}
o = [x for x in o if x['m_ObjectId'] not in sai]
g['m_Nodes'] = [n for n in g['m_Nodes'] if n['m_Id'] not in sai]
bloco = {x['m_SerializedDescriptor']: x['m_ObjectId'] for x in o if x['m_Type'].endswith('BlockNode')}
ident = lambda: uuid.uuid4().hex
def slot(tipo, n, nome, saida, **k):
    s = dict(m_SGVersion=0, m_Type='UnityEditor.ShaderGraph.' + tipo, m_ObjectId=ident(), m_Id=n, m_DisplayName=nome, m_SlotType=int(saida), m_Hidden=False,
             m_ShaderOutputName=nome.replace(' ', ''), m_StageCapability=3, m_Labels=[]); s.update(k); o.append(s); return s
def no(tipo, nome, slots, x, y, **k):
    n = dict(m_SGVersion=k.pop('versao', 0), m_Type='UnityEditor.ShaderGraph.' + tipo, m_ObjectId=ident(), m_Group=dict(m_Id=''), m_Name=nome,
             m_DrawState=dict(m_Expanded=True, m_Position=dict(serializedVersion='2', x=x, y=y, width=200.0, height=120.0)),
             m_Slots=[dict(m_Id=s['m_ObjectId']) for s in slots], synonyms=[], m_Precision=0, m_PreviewExpanded=False, m_DismissedVersion=0, m_PreviewMode=0,
             m_CustomColors=dict(m_SerializableColors=[])); n.update(k); o.append(n); g['m_Nodes'].append(dict(m_Id=n['m_ObjectId'])); return n['m_ObjectId']
v1 = dict(m_Value=0.0, m_DefaultValue=0.0, m_LiteralMode=False)
def vec(n): z = {c: 0.0 for c in 'xyzw'[:n]}; return dict(m_Value=dict(z), m_DefaultValue=dict(z))
prop = dict(m_SGVersion=0, m_Type='UnityEditor.ShaderGraph.Internal.Texture2DShaderProperty', m_ObjectId=ident(), m_Guid=dict(m_GuidSerialized=str(uuid.uuid4())),
            promotedFromAssetID='', promotedFromCategoryName='', promotedOrdering=-1, m_Name='Faixa', m_DefaultRefNameVersion=1, m_RefNameGeneratedByDisplayName='Faixa',
            m_DefaultReferenceName='_Faixa', m_OverrideReferenceName='_Faixa', m_GeneratePropertyBlock=True, m_UseCustomSlotLabel=False, m_CustomSlotLabel='',
            m_DismissedVersion=0, m_Precision=0, overrideHLSLDeclaration=False, hlslDeclarationOverride=0, m_Hidden=False,
            m_Value=dict(m_SerializedTexture='', m_Guid=''), isMainTexture=False, useTilingAndOffset=False, m_Modifiable=True, m_DefaultType=0)
o.append(prop); g['m_Properties'] = [dict(m_Id=prop['m_ObjectId'])]
next(x for x in o if x['m_Type'].endswith('CategoryData'))['m_ChildObjectList'] = [dict(m_Id=prop['m_ObjectId'])]
tex = no('PropertyNode', 'Property', [slot('Texture2DMaterialSlot', 0, 'Faixa', True, m_ShaderOutputName='Out', m_BareResource=False)], -900, 0, m_Property=dict(m_Id=prop['m_ObjectId']))
uv = no('ElementTextureUVNode', 'Element Texture UV', [slot('Vector2MaterialSlot', 0, 'Texture UV', True, **vec(2))], -900, 100)
cor = no('ElementTintNode', 'Element Tint', [slot('ColorRGBAMaterialSlot', 0, 'Tint', True, **vec(4))], -900, 200)
hora = no('TimeNode', 'Time', [slot('Vector1MaterialSlot', k, n, True, m_StageCapability=3, **v1) for k, n in enumerate(['Time', 'Sine Time', 'Cosine Time', 'Delta Time', 'Smooth Delta'])], -900, 300)
f = no('CustomFunctionNode', 'Fogo (Custom Function)', [
    slot('Texture2DInputMaterialSlot', 0, 'Faixa', False, m_BareResource=False, m_Texture=dict(m_SerializedTexture='', m_Guid=''), m_DefaultType=0),
    slot('Vector2MaterialSlot', 1, 'UV', False, **vec(2)), slot('Vector4MaterialSlot', 2, 'Tinta', False, **vec(4)), slot('Vector1MaterialSlot', 3, 'Hora', False, **v1),
    slot('Vector3MaterialSlot', 4, 'Cor', True, **vec(3)), slot('Vector1MaterialSlot', 5, 'Alfa', True, **v1)], -500, 100, versao=1,
    m_SourceType=1, m_FunctionName='Fogo', m_FunctionSource='', m_FunctionSourceUsePragmas=True, m_FunctionBody=
    'float quadro = fmod(floor(Hora * 10.0 + Tinta.r * 8.0), 8.0);\nfloat2 onde = float2((quadro + clamp(UV.x, 0.004, 0.996)) / 8.0, UV.y);\n'
    'float4 c = SAMPLE_TEXTURE2D_LOD(Faixa.tex, Faixa.samplerstate, onde, 0);\nCor = c.rgb;\nAlfa = c.a;')
def liga(a, sa, b, sb): return dict(m_OutputSlot=dict(m_Node=dict(m_Id=a), m_SlotId=sa), m_InputSlot=dict(m_Node=dict(m_Id=b), m_SlotId=sb))
g['m_Edges'] = [liga(tex, 0, f, 0), liga(uv, 0, f, 1), liga(cor, 0, f, 2), liga(hora, 0, f, 3), liga(f, 4, bloco['SurfaceDescription.BaseColor'], 0), liga(f, 5, bloco['SurfaceDescription.Alpha'], 0)]
open(sys.argv[2], 'w').write('\n\n'.join(json.dumps(x, indent=4) for x in o) + '\n')
