"""Make the generators produce identical output on Windows and Linux."""
import csv,pathlib,subprocess
_write=pathlib.Path.write_text
_read=pathlib.Path.read_text
_run=subprocess.run
def write_text(self,data,encoding=None,errors=None,newline=None):
    return _write(self,data,encoding or 'utf-8',errors,newline or '\n')
def read_text(self,encoding=None,errors=None,**more):
    return _read(self,encoding or 'utf-8',errors,**more)
def run(*args,**options):
    """Compiler diagnostics always use forward slashes."""
    if options.get('text'):options.setdefault('encoding','utf-8');options.setdefault('errors','replace')
    result=_run(*args,**options)
    if isinstance(result.stdout,str):result.stdout=result.stdout.replace('\\','/')
    return result
pathlib.Path.write_text=write_text
pathlib.Path.read_text=read_text
subprocess.run=run
csv.excel.lineterminator='\n'
