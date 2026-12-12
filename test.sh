#!/bin/sh

cp -ax 1.gif  A0.gif  ; cp -ax 1.gif  a0.gif
cp -ax 1.gif  A1.gif  ; cp -ax 1.gif  a1.gif
cp -ax 2.tex  B2.tex  ; cp -ax 2.tex  b2.tex

gzip 	a0.gif 
gzip 	A0.gif
diff 	a0.gif.gz 	A0.gif.gz

base64 	a0.gif.gz > 	a0.gif.gz.b64
base64 	A0.gif.gz > 	A0.gif.gz.b64
diff   	a0.gif.gz.b64 	A0.gif.gz.b64

bzip2 	a1.gif 
bzip2 	A1.gif
diff 	a1.gif.bz2 	A1.gif.bz2

base64 	a1.gif.bz2 > 	a1.gif.bz2.b64
base64 	A1.gif.bz2 > 	A1.gif.bz2.b64
diff 	a1.gif.bz2.b64 	A1.gif.bz2.b64




