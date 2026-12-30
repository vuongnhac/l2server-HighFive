"""Syntax-tree translation of L2J Java scripts to C#.

One-time porting aid: output belongs in Ports/ and is maintained by hand afterwards.
Needs: pip install tree_sitter tree_sitter_java
Usage: python -X utf8 tools/java_port.py <Script.java> <output folder>
"""
import re,sys
from pathlib import Path
from tree_sitter import Language,Parser
import tree_sitter_java as tj
PARSER=Parser(Language(tj.language()))
KEYWORDS={'event','object','params','is','in','out','ref','base','lock','string','checked','operator','delegate','decimal','override','as','fixed','internal','struct','namespace','readonly','typeof','uint','using','virtual','stackalloc','sizeof','explicit','implicit','extern','foreach','goto','unsafe'}
TYPES={'boolean':'bool','String':'string','Integer':'int','Long':'long','Double':'double','Boolean':'bool','Object':'object','Byte':'byte','Short':'short','Float':'float',
 'HashMap':'Map','ConcurrentHashMap':'Map','LinkedHashMap':'Map','TreeMap':'Map','EnumMap':'Map','HashSet':'Set','EnumSet':'Set',
 'ArrayList':'List','CopyOnWriteArrayList':'List','LinkedList':'List','Collection':'ICollection',
 'Monster':'Npc','Attackable':'Npc','GrandBoss':'Npc','RaidBoss':'Npc','Summon':'Npc','Playable':'Creature','Merchant':'Npc',
 'Runnable':'Action','Consumer':'Action','Predicate':'Func','Exception':'Exception','IllegalStateException':'InvalidOperationException','NullPointerException':'NullReferenceException','ILocational':'IPositionable','Spawn':'SpawnPoint','Instance':'WorldInstance','NpcTemplate':'Species'}
RACES={'HUMAN','ELF','DARK_ELF','ORC','DWARF','KAMAEL'}
STATIC={'Integer':'JInteger','Long':'JLong','Math':'JMath','String':'JString','Character':'JCharacter','Boolean':'JBoolean','Double':'JDouble',
 'List':'ListOf','Set':'SetOf','Map':'MapOf','EnumSet':'SetOf','ConcurrentHashMap':'JConcurrent','System':'JSystem'}
MARK={'Monster','Attackable'}
class Port:
    def __init__(s,path):
        s.src=Path(path).read_bytes();s.root=PARSER.parse(s.src).root_node;s.path=Path(path)
        s.fields=set();s.enums={};s.nested=set();s.mutated=set();s.methods=set()
        s.scan(s.root,[])
    def t(s,n):return s.src[n.start_byte:n.end_byte].decode()
    def scan(s,n,ctx):
        if n.type=='field_declaration':
            for d in n.children:
                if d.type=='variable_declarator':s.fields.add(s.t(d.child_by_field_name('name')))
        if n.type=='enum_declaration':
            s.enums[s.t(n.child_by_field_name('name'))]=[s.t(c.child_by_field_name('name')) for c in n.child_by_field_name('body').children if c.type=='enum_constant']
        if n.type=='method_declaration':s.methods.add(s.t(n.child_by_field_name('name')))
        inside=ctx
        if n.type in('method_declaration','constructor_declaration','static_initializer'):inside=ctx+[n.type]
        if n.type=='method_invocation' and 'method_declaration' in ctx:
            o=n.child_by_field_name('object')
            if o is not None and s.t(n.child_by_field_name('name')) in('add','put','remove','clear','addAll','putIfAbsent','incrementAndGet','decrementAndGet','set','removeIf'):s.mutated.add(s.t(o))
        for c in n.children:s.scan(c,inside)
    # generic splice: keep original whitespace and comments between children
    def splice(s,n):
        if not n.children:return s.t(n)
        out=[];pos=n.start_byte
        for c in n.children:
            out.append(s.src[pos:c.start_byte].decode());out.append(s.e(c));pos=c.end_byte
        out.append(s.src[pos:n.end_byte].decode());return ''.join(out)
    def e(s,n):
        f=getattr(s,'n_'+n.type,None)
        return f(n) if f else s.splice(n)
    def f(s,n,name):
        c=n.child_by_field_name(name);return s.e(c) if c is not None else ''
    def drop(s,n):return ''
    n_package_declaration=n_import_declaration=drop
    def n_boolean_type(s,n):return 'bool'
    def n_identifier(s,n):
        t=s.t(n);return '@'+t if t in KEYWORDS else t
    def n_type_identifier(s,n):
        t=s.t(n);return TYPES.get(t,t)
    def n_scoped_type_identifier(s,n):return s.e(n.children[-1]) if s.t(n).startswith('Map.') else s.splice(n)
    def n_generic_type(s,n):
        name=s.e(n.children[0]);args=[c for c in n.children[1].children if c.is_named]
        if not args:return name+'<>'
        a=[s.e(c) for c in args]
        if s.t(n.children[0])=='Predicate':a.append('bool')
        return name+'<'+', '.join(a)+'>'
    def n_wildcard(s,n):return s.e(n.children[-1]) if len(n.children)>1 else 'object'
    def mods(s,n):
        m=[c for c in n.children if c.type=='modifiers']
        if not m:return [],[],''
        words=[];ann=[]
        for c in m[0].children:
            if 'annotation' in c.type:ann.append(c)
            elif 'comment' not in c.type:words.append(s.t(c))
        return words,ann,''
    def attrs(s,ann):
        out=[]
        for a in ann:
            name=s.t(a.child_by_field_name('name'))
            if name in('Override','SuppressWarnings','FunctionalInterface','SafeVarargs'):continue
            g=a.child_by_field_name('arguments')
            args='' if g is None else s.e(g)
            args=re.sub(r'\{([^}]*)\}',r'\1',args)
            out.append(f'[{name}{args}]')
        return ''.join(x+'\n\t' for x in out)
    def n_class_declaration(s,n):
        w,ann,_=s.mods(n);name=s.f(n,'name');top=n.parent.type=='program'
        m='internal ' if top or 'public' in w else 'public '
        if 'abstract' in w:m+='abstract '
        elif 'final' in w and not top:m+='sealed '
        bases=[]
        sup=n.child_by_field_name('superclass')
        if sup is not None:
            b=s.e(sup.children[-1]);bases.append({'Script':'WorldScript','Quest':'WorldScript'}.get(b,b))
        itf=n.child_by_field_name('interfaces')
        if itf is not None:bases+= [s.e(c) for c in itf.children[-1].children if c.is_named and s.t(c)!='IXmlReader']
        tp=s.f(n,'type_parameters')
        return s.attrs(ann)+m+'class '+name+tp+(' : '+', '.join(bases) if bases else '')+'\n'+s.indent(n)+s.f(n,'body')
    def indent(s,n):
        i=s.src.rfind(b'\n',0,n.start_byte)+1;return re.match(rb'[\t ]*',s.src[i:]).group().decode()
    def n_enum_declaration(s,n):
        w,ann,_=s.mods(n);name=s.f(n,'name');body=n.child_by_field_name('body')
        cons=[c for c in body.children if c.type=='enum_constant'];decl=[c for c in body.children if c.type=='enum_body_declarations']
        if not decl:return 'public enum '+name+' { '+', '.join(s.f(c,'name') for c in cons)+' }'
        ind=s.indent(n)+'\t';out=['public sealed class '+name+' : JEnum<'+name+'>','\n'+s.indent(n)+'{\n']
        for i,c in enumerate(cons):
            a=c.child_by_field_name('arguments');out.append(f"{ind}public static readonly {name} {s.f(c,'name')} = new{s.e(a) if a is not None else '()'} {{ Name = \"{s.f(c,'name')}\", Order = {i} }};\n")
        for d in decl:
            for c in d.children:
                if c.is_named:
                    x=s.e(c);out.append(ind+x+'\n')
        return ''.join(out)+s.indent(n)+'}'
    def member(s,n,w):
        acc=next((a for a in('public','protected','private') if a in w),'internal')
        # Java outer classes can read private members of nested classes.
        depth=0;p=n.parent
        while p is not None:
            if p.type in('class_declaration','enum_declaration','record_declaration','interface_declaration'):depth+=1
            p=p.parent
        if depth>1 and acc in('private','internal'):acc='public'
        return acc
    def n_field_declaration(s,n):
        w,ann,_=s.mods(n);acc=s.member(n,w)
        typ=s.f(n,'type');decl=[c for c in n.children if c.type=='variable_declarator'];static='static' in w;final='final' in w
        init=decl[0].child_by_field_name('value');it=s.t(init) if init is not None else ''
        prim=typ in('int','long','double','string','float','byte','short','char','bool')
        nm=s.t(decl[0].child_by_field_name('name'))
        if static and final and prim and init is not None and '(' not in re.sub(r'"[^"]*"|\(int\)|\(long\)|\([\w\s*+/-]*\)','',it) and 'getInstance' not in it:m='const '
        elif static and final:m='static readonly '
        elif final:m='readonly '
        else:m=''
        # world scripts exist once per realm, so mutable Java statics become instance state
        if m=='static readonly ' and ('getInstance()' in it or nm in s.mutated):m='readonly '
        if typ=='Logger':return ''
        return s.attrs(ann)+acc+' '+m+typ+' '+', '.join(s.declarator(c,typ,True) for c in decl)+';'
    def declarator(s,n,typ,field=False):
        name=s.f(n,'name');v=n.child_by_field_name('value')
        if v is None:return name
        x=s.arrayinit(v,typ) if v.type=='array_initializer' else s.e(v)
        return name+' = '+x
    def arrayinit(s,n,typ):
        el=typ[:-2] if typ.endswith('[]') else 'object'
        parts=[];pos=n.start_byte
        for c in n.children:
            parts.append(s.src[pos:c.start_byte].decode());parts.append(s.arrayinit(c,el) if c.type=='array_initializer' else s.e(c));pos=c.end_byte
        return 'new '+typ+' '+''.join(parts)
    def n_array_creation_expression(s,n):
        v=n.child_by_field_name('value')
        if v is not None:
            typ=s.f(n,'type')+'[]'*s.t(n.child_by_field_name('dimensions')).count('[');return s.arrayinit(v,typ)
        return s.splice(n)
    def n_local_variable_declaration(s,n):
        typ=s.f(n,'type');decl=[c for c in n.children if c.type=='variable_declarator']
        init=decl[0].child_by_field_name('value')
        if n.child_by_field_name('type').type=='type_identifier' and s.t(n.child_by_field_name('type')) in('Integer','Long','Double','Boolean'):typ+='?'
        return typ+' '+', '.join(s.declarator(c,typ) for c in decl)+';'
    def n_formal_parameters(s,n):return '('+', '.join(s.e(c) for c in n.children if c.is_named and 'comment' not in c.type)+')'
    def n_formal_parameter(s,n):
        typ=s.f(n,'type');d=s.f(n,'dimensions');return typ+d+' '+s.f(n,'name')
    def n_spread_parameter(s,n):
        c=[c for c in n.children if c.is_named and c.type!='modifiers'];return 'params '+s.e(c[0])+'[] '+s.e(c[1])
    def n_method_declaration(s,n):
        w,ann,_=s.mods(n);name=s.f(n,'name')
        if name=='main' and 'static' in w:return ''
        over=any(s.t(a.child_by_field_name('name'))=='Override' for a in ann)
        acc=s.member(n,w)
        if over:acc='public'
        m=acc+(' override' if over else ' abstract' if 'abstract' in w else '')
        nested=s.member(n,['private'])=='public'
        if 'static' in w and nested:m+=' static'
        body=n.child_by_field_name('body')
        tp=s.f(n,'type_parameters')
        return s.attrs(ann)+m+' '+s.f(n,'type')+' '+name+tp+s.f(n,'parameters')+('\n'+s.indent(n)+s.e(body) if body is not None else ';')
    def n_constructor_declaration(s,n):
        w,ann,_=s.mods(n);body=n.child_by_field_name('body')
        call=next((c for c in body.children if c.type=='explicit_constructor_invocation'),None);b=s.e(body);init=''
        if call is not None:
            kind='base' if s.t(call).startswith('super') else 'this';init=' : '+kind+s.f(call,'arguments')
        return s.member(n,w)+' '+s.f(n,'name')+s.f(n,'parameters')+init+'\n'+s.indent(n)+b
    n_explicit_constructor_invocation=drop
    def n_static_initializer(s,n):
        c=n
        while c.type!='class_declaration':c=c.parent
        inits=[x for x in c.child_by_field_name('body').children if x.type=='static_initializer']
        if n.start_byte!=inits[0].start_byte:return ''
        return 'static '+s.t(c.child_by_field_name('name'))+'()\n'+s.indent(n)+('{\n'+''.join(s.indent(n)+'\t'+s.e(x.children[-1])+'\n' for x in inits)+s.indent(n)+'}' if len(inits)>1 else s.e(n.children[-1]))
    def n_block(s,n):return s.splice(n)
    def n_enhanced_for_statement(s,n):
        return 'foreach ('+s.f(n,'type')+' '+s.f(n,'name')+' in Each('+s.f(n,'value')+'))'+s.gap(n,'body')
    def gap(s,n,name):
        c=n.child_by_field_name(name);p=c.prev_sibling;return s.src[p.end_byte:c.start_byte].decode()+s.e(c)
    def n_instanceof_expression(s,n):
        t=[c for c in n.children if c.type!='final'];return s.e(t[0])+' is '+' '.join(s.e(c) for c in t[2:])
    def n_lambda_expression(s,n):return s.f(n,'parameters')+' => '+s.f(n,'body')
    def n_method_reference(s,n):return s.e(n.children[0])+'.'+s.e(n.children[-1])
    def n_synchronized_statement(s,n):return s.splice(n).replace('synchronized','lock',1)
    def n_class_literal(s,n):return 'typeof('+s.e(n.children[0])+')'
    def n_cast_expression(s,n):return s.splice(n)
    def n_field_access(s,n):
        o=n.child_by_field_name('object');f=s.t(n.child_by_field_name('field'));t=s.t(o)
        if f=='length':return s.e(o)+'.Length'
        if t in STATIC and t not in s.fields:return STATIC[t]+'.'+f
        return s.e(o)+'.'+(('@'+f) if f in KEYWORDS else f)
    def n_super(s,n):return 'base'
    def n_object_creation_expression(s,n):
        a=n.child_by_field_name('type');body=next((c for c in n.children if c.type=='class_body'),None)
        if body is not None:raise ValueError('anonymous class in '+s.path.name)
        typ=s.e(a);args=s.f(n,'arguments')
        return 'new'+args if typ.endswith('<>') else 'new '+typ+args
    def n_method_invocation(s,n):
        o=n.child_by_field_name('object');name=s.t(n.child_by_field_name('name'));an=n.child_by_field_name('arguments')
        args=[c for c in an.children if c.is_named and 'comment' not in c.type];gen='';out=[]
        if name in('getSimpleName','getName') and o is not None and o.type=='class_literal':return '"'+s.t(o.children[0])+'"'
        for c in args:
            if c.type=='class_literal':
                t=s.t(c.children[0]);gen='<'+TYPES.get(t,t)+'>'
                if t in MARK:out.append('Kind.'+t)
            else:out.append(s.e(c))
        name={'getInstanceWorld':'getWorldInstance'}.get(name,name)
        if name=='getClass' and not args:name='GetType'
        if name=='getSimpleName':return (s.e(o)+'.Name').replace('this.GetType','GetType')
        if name=='toString' and not args and o is not None:return 'JString.valueOf('+s.e(o)+')'
        call=name+gen+'('+', '.join(out)+')'
        if o is None:return ('@' if name in KEYWORDS else '')+call
        t=s.t(o)
        ob=STATIC[t] if t in STATIC and t not in s.fields and o.type=='identifier' else s.e(o)
        between=s.src[o.end_byte:n.child_by_field_name('name').start_byte].decode()
        return ob+(between if '\n' in between else '.')+call
    def abrupt(s,x):
        k=x.type
        if k in('return_statement','break_statement','continue_statement','throw_statement'):return True
        if k=='block':
            b=[c for c in x.children if c.is_named and 'comment' not in c.type];return bool(b) and s.abrupt(b[-1])
        if k=='if_statement':
            c,a=x.child_by_field_name('consequence'),x.child_by_field_name('alternative');return a is not None and s.abrupt(c) and s.abrupt(a)
        return False
    def label(s,l):
        c=[x for x in l.children if x.is_named]
        if not c:return ['default']
        out=[]
        for x in c:
            t=s.e(x)
            if x.type=='identifier' and t not in s.fields:
                owner=next((k for k,v in s.enums.items() if t in v),None);t=(owner or ('Race' if t in RACES else 'PlayerClass'))+'.'+t
            out.append(t)
        return out
    def n_switch_block(s,n):
        groups=[c for c in n.children if c.type=='switch_block_statement_group'];out=[];pos=n.start_byte
        for g_i,g in enumerate(groups):
            out.append(s.src[pos:g.start_byte].decode());pos=g.end_byte
            ind=s.indent(g);body=[c for c in g.children if c.type!='switch_label' and c.type!=':'];p=g.start_byte;stm=[]
            for c in g.children:
                out.append(s.src[p:c.start_byte].decode());p=c.end_byte
                if c.type=='switch_label':
                    ls=s.label(c);out.append(ls[0] if ls==['default'] else (':\n'+ind).join('case '+l for l in ls))
                else:
                    out.append(s.e(c))
                    if c.is_named and 'comment' not in c.type:stm.append(c)
            if stm and not s.abrupt(stm[-1]):
                if g is groups[-1]:tail='break;'
                else:
                    nx=next(c for c in groups[g_i+1].children if c.type=='switch_label');l=s.label(nx)[0];tail='goto '+(l if l=='default' else 'case '+l)+';'
                out.append('\n'+ind+'\t'+tail)
            elif not stm and g is groups[-1]:out.append('\n'+ind+'\tbreak;')
        out.append(s.src[pos:n.end_byte].decode());return ''.join(out)
    def n_modifiers(s,n):return ''
    def n_throws(s,n):return ''
    def n_catch_formal_parameter(s,n):
        c=[c for c in n.children if c.is_named and c.type!='modifiers'];return s.e(c[0])+' '+s.e(c[1])
    def n_hex_integer_literal(s,n):
        t=s.t(n);return 'unchecked((int)'+t+')' if re.fullmatch(r'0x[89a-fA-F][0-9a-fA-F]{7}',t) else t
    def emit(s):
        body=''.join(s.e(c)+'\n' for c in s.root.children if c.type in('class_declaration','enum_declaration','interface_declaration'))
        doc=next((c for c in s.root.children if c.type=='block_comment' and b'@author' in c.text),None)
        head=(s.t(doc)+'\n') if doc is not None else ''
        body='\n'.join(l.rstrip() for l in body.splitlines());body=re.sub(r'\n{3,}','\n\n',body)
        return '#nullable disable\n#pragma warning disable 0162,0414,0219,0108,0649,0168,0169\nusing HighFiveQuests;\nusing static HighFiveWorld.Java;\nnamespace HighFiveWorld;\n\n'+head+body+'\n'
if __name__=='__main__':
    for p in sys.argv[1:-1]:
        x=Port(p);Path(sys.argv[-1],x.path.stem+'.cs').write_text(x.emit(),encoding='utf-8',newline='\n')
