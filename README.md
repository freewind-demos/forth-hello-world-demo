# Forth Hello World Demo

这是一个简单的 Forth 程序，演示如何在 Forth 中输出 "Hello, World!"。

## 什么是 Forth？

Forth 是一种基于堆栈的编程语言，由 Charles H. Moore 在 1960 年代发明。它以其简洁性和高效性著称，特别适合嵌入式系统和资源受限的环境。Forth 的核心特点包括：

- 基于堆栈的操作（后进先出 LIFO）
- 逆波兰表示法（RPN）语法
- 高度可扩展性
- 交互式解释器

## 运行方式

```bash
gforth hello.fs
```

## 代码解释

```forth
: HELLO ( -- )
    ." Hello, World!" CR
;
```

- `: HELLO` - 定义一个名为 HELLO 的新词（word/函数）
- `( -- )` - 注释，说明该词不接受参数也不返回结果
- `." Hello, World!"` - 输出字符串
- `CR` - 输出换行符
- `;` - 结束词定义

```forth
HELLO
BYE
```

- `HELLO` - 调用我们定义的词
- `BYE` - 退出 Forth 解释器

## 了解更多

- [Gforth 官方文档](https://www.gnu.org/software/gforth/)
- [Forth 语言教程](https://www.forth.org/)
- [Thinking Forth](https://www.brendorivoire.com/ Thinking-Forth.pdf)
