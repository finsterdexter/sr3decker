## Host Tab Redesign Plan

### Current Problems
- The big "Actions (by subsystem)" panel is just a passive catalog — you don't pick from it, you pick from the ComboBox below. It wastes space.
- Rulebook link buttons try to open PDFs — annoying when the PDF isn't there.
- Information is scattered without reflecting what a decker actually cares about *right now*.

### Proposed New Layout: "Host Dashboard"

**When NOT on a host:**
> "Not logged on to a host. Use the Connect tab to find and log on to a host."

**When ON a host (top to bottom):**

1. **Host Intel Bar** (compact, one line)
   - Host Name | Color-Rating | Tally | Detection Factor
   - Alert state badge (if triggered)

2. **Subsystems** (horizontal chips)
   - Access, Control, Index, Files, Slave
   - Shows what the decker knows: `Access Green-6` or `Files [?]`

3. **Icons Present** (horizontal chips)
   - Decker (blue chip)
   - Active IC (red threat chips: `Black IC r8`, `Trace r6`)
   - Crashed/defeated IC shown muted/gray

4. **Paydata** (compact table, only if discovered)
   - Name | Size | Encryption | Street Value

5. **Action Panel** (the main interactive area)
   - **Operation**: Single wide ComboBox, items prefixed with subsystem: `Access: Logon to Host`, `Files: Download`, `Cybercombat: Attack`
   - **Utility**: ComboBox (auto-suggests based on selected operation)
   - **Pool spend**: NumericUpDown
   - **Run Operation** button
   - **Resolve IC Turn** button
   - If hostile IC are present: prominent **Enter Cybercombat** button

6. **Result / Status** (bottom)
   - Last operation result or IC action text

### What Gets Removed
- The big `OperationGroups` browse panel with 6 ListBoxes (replaced by the single ComboBox)
- The `OpenRuleLink` PDF-opening buttons (citation text becomes tooltip-only)
- Separate "Picked operation" label — the ComboBox is self-explanatory

### Rulebook Citations
- Citation text (e.g., "SR3 p.220") appears in the operation's tooltip only
- No clickable links, no PDF-opening

Does this plan match what you want? If yes I'll implement it. If you want changes, tell me which parts.