-- sr3decker sidecar DB schema.
-- Holds System Operations, host templates, sheaf templates, jackpoint values, damage codes —
-- content the SR3 Matrix supplement defines but sr3gen's DB does not carry.
--
-- Runs idempotently; the initializer also maintains schema_version for future migrations.

CREATE TABLE IF NOT EXISTS schema_version (
    version INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS system_operations (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    kind TEXT NOT NULL UNIQUE,
    display_name TEXT NOT NULL,
    target_subsystem TEXT,
    tn_formula TEXT NOT NULL,
    test_category TEXT NOT NULL,
    required_utility TEXT,
    tally_modifier INTEGER NOT NULL DEFAULT 0,
    book_abbr TEXT,
    page INTEGER,
    description TEXT
);

CREATE TABLE IF NOT EXISTS host_templates (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    color TEXT NOT NULL,
    security_rating INTEGER NOT NULL,
    access_rating INTEGER NOT NULL,
    control_rating INTEGER NOT NULL,
    index_rating INTEGER NOT NULL,
    files_rating INTEGER NOT NULL,
    slave_rating INTEGER NOT NULL,
    description TEXT,
    book_abbr TEXT,
    page INTEGER
);

CREATE TABLE IF NOT EXISTS sheaf_templates (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    host_template_id INTEGER NOT NULL REFERENCES host_templates(id) ON DELETE CASCADE,
    tally_trigger INTEGER NOT NULL,
    action TEXT NOT NULL,
    ic_type TEXT,
    ic_rating INTEGER,
    notes TEXT
);

CREATE TABLE IF NOT EXISTS jackpoint_values (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    type TEXT NOT NULL,
    value INTEGER NOT NULL,
    description TEXT
);

CREATE TABLE IF NOT EXISTS damage_codes (
    code TEXT PRIMARY KEY,
    level TEXT NOT NULL,
    box_count INTEGER NOT NULL,
    description TEXT
);

CREATE TABLE IF NOT EXISTS system_colors (
    color TEXT PRIMARY KEY,
    min_rating INTEGER NOT NULL,
    max_rating INTEGER NOT NULL,
    typical_use TEXT
);

CREATE TABLE IF NOT EXISTS scenarios (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    description TEXT NOT NULL,
    host_template_id INTEGER NOT NULL REFERENCES host_templates(id) ON DELETE CASCADE,
    entry_ltg_name TEXT NOT NULL,
    entry_ltg_color TEXT NOT NULL,
    entry_ltg_rating INTEGER NOT NULL,
    default_jackpoint_name TEXT NOT NULL,
    default_jackpoint_type TEXT NOT NULL,
    default_jackpoint_value INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS grids (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL UNIQUE,
    scope TEXT NOT NULL,
    color TEXT NOT NULL,
    security_rating INTEGER NOT NULL,
    connection_type TEXT DEFAULT 'Wirecom'
);
