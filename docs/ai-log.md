# AI log

A running record of where AI helped and where it went wrong in this project, and what I did about it. 

Entry format:

```
## YYYY-MM-DD: short title
- Tool: which assistant or agent
- Task: what I asked for
- What happened: result, and what was wrong or good about it
- How I noticed: test, review, or running the app
- What I did: the fix or the decision
```

## 2026-12-12: Red phase corrections for section 2
- Tool: Junie
- Task: Red phase for section 2 (Single commands)
- What happened: (1) Tests 2.8 and 2.9 incorrectly expected the machine to remain Running after the last command, (2) the BfMachine constructor used null-forgiving operators that hid missing dependencies, and (3) the ITape interface used void methods which couldn't report errors like out-of-bounds or overflow.
- How I noticed: Author review.
- What I did: Fixed tests to expect Halted after the last command, made ITape required in the constructor with safe defaults for IInput/IOutput, and changed ITape methods to return TapeStatus.

---
