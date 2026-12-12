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

## 2026-12-12: Red phase for section 3 had a test that could never pass
- Tool: Junie
- Task: Red phase for section 3 (loops)
- What happened: Case 3.6 set cell 0 to 4 and also ran a program that sets it to 4, so a correct implementation would have produced 16 instead of 8. Case 3.4 kept a dead first machine, and two tests changed the tape in the middle of a run. The report did not say whether existing tests were changed, although I had asked.
- How I noticed: I traced the expected values by hand for each test
- What I did: replaced the test file with a corrected version prepared in a chat review
---
