\ Forth Hello World Demo
\ 这是一个简单的 Forth 程序，输出 "Hello, World!"

: HELLO ( -- )
    ." Hello, World!" CR
;

HELLO
BYE
