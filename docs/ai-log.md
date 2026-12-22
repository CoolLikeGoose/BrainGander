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

## 2026-12-12: Red phase for section 7 expected the wrong error position
- Tool: Junie
- Task: Red phase for section 7 (step limit and errors)
- What happened: Test 7.1 expected the limit error at instruction 1. The agent traced the program with the old rule "a jump lands on the bracket", which contradicts AGENTS.md and its own implementation, so a correct machine would give 2. Test 7.4 only compared a constant and left dead code behind, 7.5 used a one-command program that passes without a limit, and 7.6 packed three scenarios into one test.
- How I noticed: I traced every test by hand against the jump convention
- What I did: replaced the test file with a corrected version prepared in a chat review
## 2026-12-22: Section 4 passed review, but missed boundaries and left a messy SimpleTape
- Tool: Junie
- Task: Red and green phases for section 4 (cell arithmetic)
- What happened: The red-phase tests had correct values but only probed the extreme points (255 + 1, 0 - 1), not the edges that must stay valid (254 + 1, writing 255, writing 256), and test 4.15 did not check the error position. The green SimpleTape passed every test, but it kept an unused parameter, duplicated the wrap logic in two branches, and silently returned Ok for an unknown overflow mode. The report said "Notes: None" and left out the assumptions and the git status I had asked for.
- How I noticed: reading the tests and the code, tracing the values by hand
- What I did: added boundary tests and the missing assertions, and replaced the arithmetic with one Store path that throws on an unknown mode

