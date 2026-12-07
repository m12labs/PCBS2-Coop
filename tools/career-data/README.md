# Career job data

`extract_career_jobs.py` reads the Career job tables from an installed game. It only reads the game's files.

```powershell
pip install UnityPy
python -I tools/career-data/extract_career_jobs.py --game <GameDir>
```

It writes to `artiffacts/career-data/` (git-ignored):

- `sheets/`: the game's spreadsheet TextAssets (`Career - Jobs`, `Career - Objectives`, `Career - Random Jobs`, `Level XP Balance`, part sheets and others).
- `career-jobs.json`: levels, every job with its decoded tasks, effective level, multi-PC parts and replies, the suggested order, random job templates and text-only job keys.
- `story-table.md`, `random-jobs.md`, `replies.md`: the tables in [the Career job reference](../../docs/research/career-jobs.md).

After a game update, rerun it and compare the tables with the reference. The checklist's mission numbers follow the suggested order. If the order changes, renumber only new missions so existing IDs keep their recorded results.
