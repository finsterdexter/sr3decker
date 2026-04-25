-- Seed data for sr3decker sidecar DB. Safe to re-run — all inserts gated on existing-row checks.

-- System Operations (subset — core operations + frequently-used supplement ops).
-- tn_formula is human-readable; the engine pulls the numeric TN from target_subsystem on the host.
INSERT OR IGNORE INTO system_operations
  (kind, display_name, target_subsystem, tn_formula, test_category, required_utility, tally_modifier, book_abbr, page, description)
VALUES
  -- Core rulebook (SR3 p.214–219)
  ('LogonToHost',       'Log On to Host',        'Access',  'Access',           'Interrogation', 'Deception', 0, 'sr3', 215, 'Establish an access session on a host.'),
  ('LogonToLtg',        'Log On to LTG',         NULL,      'LTG rating',       'Interrogation', NULL,        0, 'sr3', 215, 'Establish a session on a local telecommunications grid.'),
  ('LogonToRtg',        'Log On to RTG',         NULL,      'RTG rating',       'Interrogation', NULL,        0, 'sr3', 218, 'Establish a session on a regional telecommunications grid.'),
  ('LogonToPltg',       'Log On to PLTG',        NULL,      'PLTG rating',      'Interrogation', NULL,        0, 'sr3', 218, 'Establish a session on a private local telecommunications grid.'),
  ('AnalyzeHost',       'Analyze Host',          'Index',   'Index',            'Interrogation', 'Analyze',   0, 'sr3', 215, 'Reveal host rating, subsystem colours, and security codes.'),
  ('AnalyzeIcon',       'Analyze Icon',          'Index',   'Index',            'Interrogation', 'Analyze',   0, 'sr3', 215, 'Identify another icon in the same node.'),
  ('AnalyzeSubsystem',  'Analyze Subsystem',     'Index',   'Index',            'Interrogation', 'Analyze',   0, 'sr3', 215, 'Reveal a single subsystem rating for a host.'),
  ('AnalyzeSecurity',   'Analyze Security',      'Index',   'Index',            'Interrogation', 'Analyze',   0, 'sr3', 215, 'Reveal the next step of the security sheaf (rough outline).'),
  ('ControlSlave',      'Control Slave',         'Slave',   'Slave',            'Monitored',     NULL,        0, 'sr3', 214, 'Take control of a slaved device (camera, maglock, drone, etc.).'),
  ('DecryptAccess',     'Decrypt Access',        'Access',  'Access',           'Interrogation', 'Decrypt',   0, 'sr3', 214, 'Defeat scramble IC on an access channel or SAN.'),
  ('DecryptFile',       'Decrypt File',          'Files',   'Files',            'Interrogation', 'Decrypt',   0, 'sr3', 214, 'Defeat encryption on a file so it can be read or downloaded.'),
  ('DecryptSlave',      'Decrypt Slave',         'Slave',   'Slave',            'Interrogation', 'Decrypt',   0, 'sr3', 214, 'Defeat encryption on a slaved device''s control channel.'),
  ('DownloadFile',      'Download File',         'Files',   'Files',            'Monitored',     NULL,        0, 'sr3', 216, 'Copy a file from the host to the decker''s deck.'),
  ('EditFile',          'Edit File',             'Files',   'Files',            'Monitored',     NULL,        0, 'sr3', 216, 'Modify a file on the host.'),
  ('EditSlave',         'Edit Slave',            'Slave',   'Slave',            'Monitored',     NULL,        0, 'sr3', 214, 'Modify data sent to or received from a slaved device.'),
  ('GracefulLogoff',    'Graceful Logoff',       NULL,      'current host tally','Interrogation', NULL,        0, 'sr3', 217, 'Exit the host cleanly — tally does not escalate to the next grid.'),
  ('JackOut',           'Jack Out',              NULL,      'current host tally','Interrogation', NULL,        0, 'sr3', 217, 'Abrupt disconnect — risks dump shock.'),
  ('LocateAccessNode',  'Locate Access Node',    'Index',   'Index',            'Interrogation', 'Browse',    0, 'sr3', 214, 'Find a system access node (SAN) on a grid.'),
  ('LocateFile',        'Locate File',           'Index',   'Index',            'Interrogation', 'Browse',    0, 'sr3', 216, 'Find a specific file on a host.'),
  ('LocateDecker',      'Locate Decker',         'Index',   'Index',            'Interrogation', 'Scanner',   0, 'sr3', 216, 'Locate another decker on the matrix.'),
  ('LocateHost',        'Locate Host',           NULL,      'LTG rating',       'Interrogation', 'Browse',    0, 'sr3', 216, 'Find a host by name or address via an LTG index.'),
  ('LocatePltg',        'Locate PLTG',           NULL,      'RTG rating',       'Interrogation', 'Browse',    0, 'sr3', 216, 'Find a private local telecommunications grid via an RTG index.'),
  ('LocateFrame',       'Locate Frame',          'Index',   'Index',            'Interrogation', 'Scanner',   0, 'mat', 100, 'Find a frame or agent active in the node.'),
  ('LocateIc',          'Locate IC',             'Index',   'Index',            'Interrogation', 'Browse',    0, 'sr3', 216, 'Find an IC program active in the node.'),
  ('LocateSlave',       'Locate Slave',          'Index',   'Index',            'Interrogation', 'Browse',    0, 'sr3', 216, 'Find a slaved device on a host or grid.'),
  ('MakeComcall',       'Make Comcall',          NULL,      'grid rating',      'Interrogation', NULL,        0, 'sr3', 218, 'Place a voice or video call through the Matrix.'),
  ('MonitorSlave',      'Monitor Slave',         'Slave',   'Slave',            'Ongoing',       NULL,        0, 'sr3', 218, 'Tap into a slaved device (camera, maglock, etc.).'),
  ('NullOperation',     'Null Operation',        NULL,      '2',                'Interrogation', NULL,        0, 'sr3', 217, 'Cover action used to burn time.'),
  ('ReadFile',          'Read File',             'Files',   'Files',            'Interrogation', NULL,        0, 'sr3', 217, 'Read a file without downloading it.'),
  ('SwapMemory',        'Swap Memory',           NULL,      'deck Active Memory','Interrogation', NULL,        0, 'sr3', 218, 'Swap utilities between active and storage memory.'),
  ('TapComcall',        'Tap Comcall',           NULL,      'grid rating',      'Monitored',     NULL,        0, 'sr3', 218, 'Eavesdrop on a Matrix comcall in progress.'),
  ('UploadFile',        'Upload File',           'Files',   'Files',            'Monitored',     NULL,        0, 'sr3', 216, 'Copy a file from the deck onto the host.'),
  ('ValidateAccount',   'Validate Account',      'Access',  'Access',           'Interrogation', 'Validate',  0, 'sr3', 219, 'Forge or validate account credentials on a host.'),
  ('TransferData',      'Transfer Data',         'Files',   'Files',            'Monitored',     NULL,        0, 'sr3', 219, 'Move data between the host and another destination.'),

  -- Matrix supplement (p.95–102)
  ('AbortHostShutdown', 'Abort Host Shutdown',   'Control', 'Control',          'Interrogation', NULL,        0, 'mat', 95,  'Cancel a host shutdown triggered by the sheaf.'),
  ('AlterIcon',         'Alter Icon',            NULL,      'MPCP',             'Interrogation', 'Camo',      0, 'mat', 95,  'Change the decker''s or another icon''s appearance.'),
  ('AnalyzeOperation',  'Analyze Operation',     'Index',   'Index',            'Interrogation', 'Analyze',   0, 'mat', 96,  'Identify an ongoing operation by another user.'),
  ('BlockSystemOperation','Block System Operation','Control','Control',         'Interrogation', NULL,        0, 'mat', 96,  'Interrupt another user''s system operation.'),
  ('CrashApplication',  'Crash Application',     'Control', 'Control',          'Interrogation', 'Crash',     0, 'mat', 96,  'Terminate a running application on the host.'),
  ('CrashHost',         'Crash Host',            'Control', 'Control',          'Interrogation', 'Crash',     2, 'mat', 96,  'Bring the host down hard — high-tally action.'),
  ('Decoy',             'Decoy',                 NULL,      'MPCP',             'Ongoing',       'Camo',      0, 'mat', 98,  'Leave a false trail of actions.'),
  ('DisarmDataBomb',    'Disarm Data Bomb',      'Files',   'Files',            'Interrogation', 'Defuse',    0, 'mat', 98,  'Defuse a data bomb protecting a file.'),
  ('Disinfect',         'Disinfect',             'Files',   'Files',            'Interrogation', 'Medic',     0, 'mat', 98,  'Clean a worm infection from a deck or host.'),
  ('DumpLog',           'Dump Log',              'Index',   'Index',            'Interrogation', 'Purge',     0, 'mat', 98,  'Erase security logs of the decker''s activity.'),
  ('EncryptAccess',     'Encrypt Access',        'Access',  'Access',           'Interrogation', 'Encrypt',   0, 'mat', 98,  'Encrypt the host''s access subsystem.'),
  ('EncryptFile',       'Encrypt File',          'Files',   'Files',            'Interrogation', 'Encrypt',   0, 'mat', 99,  'Encrypt a file against future reads.'),
  ('EncryptSlave',      'Encrypt Slave',         'Slave',   'Slave',            'Interrogation', 'Encrypt',   0, 'mat', 99,  'Encrypt a slaved device''s control channel.'),
  ('FreezeVanishingSan','Freeze Vanishing SAN',  'Control', 'Control',          'Interrogation', NULL,        0, 'mat', 99,  'Prevent a SAN from disconnecting.'),
  ('Infect',            'Infect',                'Files',   'Files',            'Interrogation', NULL,        1, 'mat', 99,  'Install a worm or agent on a host.'),
  ('InterceptData',     'Intercept Data',        'Slave',   'Slave',            'Ongoing',       'Sniffer',   0, 'mat', 99,  'Eavesdrop on data flowing across a slaved link.'),
  ('InvalidateAccount', 'Invalidate Account',    'Access',  'Access',           'Interrogation', NULL,        0, 'mat', 100, 'Revoke an existing account.'),
  ('LocatePaydata',     'Locate Paydata',        'Index',   'Index',            'Interrogation', 'Browse',    0, 'mat', 100, 'Find paydata hidden in the host''s files.'),
  ('LocateTortoiseUsers','Locate Tortoise Users','Index',   'Index',            'Interrogation', 'Scanner',   0, 'mat', 100, 'Find decker users running in tortoise mode.'),
  ('PayOffPaydata',     'Pay Off Paydata',       NULL,      'Computer skill',   'Interrogation', NULL,        0, 'mat', 100, 'Sell downloaded and decrypted paydata to a fence for nuyen.'),
  ('RedirectDatatrail', 'Redirect Datatrail',    NULL,      'MPCP',             'Interrogation', 'Relocate',  0, 'mat', 100, 'Reroute the decker''s datatrail.'),
  ('RelocateTrace',     'Relocate Trace',        NULL,      'MPCP',             'Interrogation', 'Relocate',  0, 'mat', 100, 'Point an active trace at a decoy address.'),
  ('RestrictIcon',      'Restrict Icon',         'Control', 'Control',          'Interrogation', NULL,        0, 'mat', 101, 'Freeze another icon in place.'),
  ('ScanIcon',          'Scan Icon',             'Index',   'Index',            'Interrogation', 'Scanner',   0, 'mat', 101, 'Analyze an icon''s signature.'),
  ('SendData',          'Send Data',             'Slave',   'Slave',            'Interrogation', NULL,        0, 'mat', 101, 'Push data to a slaved device.'),
  ('TraceMxpAddress',   'Trace MXP Address',     NULL,      'MPCP',             'Ongoing',       'Track',     0, 'mat', 101, 'Track a decker''s MXP address.'),
  ('Triangulate',       'Triangulate',           NULL,      'MPCP',             'Ongoing',       'Triangulation', 0, 'mat', 101, 'Triangulate a real-world physical location.'),
  ('SpoofJackpoint',    'Spoof Jackpoint',       NULL,      'MPCP',             'Interrogation', 'Spoof',     0, 'mat', 39,  'Spoof a jackpoint for anonymous access.');

-- Host templates — 4 canonical samples across the color spectrum.
-- Additional hosts are generated procedurally via HostGenerator per SR3 core p.205.
INSERT OR IGNORE INTO host_templates
  (id, name, color, security_rating, access_rating, control_rating, index_rating, files_rating, slave_rating, description, book_abbr, page)
VALUES
  (1, 'Neighborhood BBS',     'Blue',   3,  3,  3,  3,  3,  3, 'Low-security public host — typical for mom-and-pop business.', 'sr3', 203),
  (2, 'Corp Office Node',     'Green',  5,  5,  5,  5,  5,  4, 'Mid-security corporate LAN — most salaryman nodes.',          'sr3', 203),
  (3, 'Aztechnology R&D',     'Orange', 8,  8,  8,  7,  9,  7, 'Restricted research node. Bring your A-game.',               'sr3', 203),
  (4, 'Ares Military Grid',   'Red',   11, 11, 12, 10, 11, 10, 'Military / high-threat node. Black IC likely.',              'sr3', 203);

-- Sheaf steps — escalating IC deployment per host template.
INSERT OR IGNORE INTO sheaf_templates
  (host_template_id, tally_trigger, action, ic_type, ic_rating, notes)
VALUES
  -- Blue-3
  (1, 3,  'LaunchIc',   'Probe',       3, 'Log a probe.'),
  (1, 6,  'PassiveAlert',NULL,         NULL, 'Flag the decker''s presence to security.'),
  (1, 9,  'ActiveAlert', NULL,         NULL, 'Escalate — security decker paged.'),
  -- Green-5
  (2, 4,  'LaunchIc',   'Probe',       4, 'Probe scouts the node.'),
  (2, 8,  'LaunchIc',   'Scramble',    5, 'Scramble IC activates.'),
  (2, 12, 'LaunchIc',   'Trace',       5, 'Trace begins.'),
  (2, 16, 'ActiveAlert', NULL,         NULL, 'Host raises active alert.'),
  -- Orange-8
  (3, 4,  'LaunchIc',   'Probe',       6, 'High-rating probe.'),
  (3, 9,  'LaunchIc',   'Scramble',    7, 'Scramble IC deployed.'),
  (3, 13, 'LaunchIc',   'Ripper',      7, 'Ripper IC attacks the deck.'),
  (3, 18, 'ActiveAlert', NULL,         NULL, 'Active alert — red-team called.'),
  (3, 25, 'LaunchIc',   'Sparky',      8, 'Sparky IC — lethal cyberdeck attack.'),
  -- Red-11
  (4, 3,  'LaunchIc',   'Probe',       10,'High-rating probe.'),
  (4, 7,  'LaunchIc',   'Scramble',    10,'Scramble deployed.'),
  (4, 11, 'LaunchIc',   'Killer',      10,'Killer IC engages.'),
  (4, 16, 'ActiveAlert', NULL,         NULL, 'Full active alert.'),
  (4, 20, 'LaunchIc',   'Sparky',      11,'Sparky IC.'),
  (4, 25, 'LaunchIc',   'Blaster',     12,'Blaster IC — black-hat protocol.');

-- Jackpoint values (Matrix supp. p.30–32 — simplified).
INSERT OR IGNORE INTO jackpoint_values
  (name, type, value, description)
VALUES
  ('Datajack (Standard)',    'Datajack',  4, 'Standard datajack cyberware interface.'),
  ('Datajack (High-End)',    'Datajack',  6, 'Higher-grade interface — reduces tortoise penalty.'),
  ('Trodes',                 'Trodes',    2, 'Induction trodes — no surgery needed, slower response.'),
  ('Public Terminal',        'Hardwired', 3, 'Typical bar or corp kiosk terminal.'),
  ('Private Hardline',       'Hardwired', 5, 'Leased hardline connection — lower detection risk.'),
  ('Personal Wireless',      'Wireless',  4, 'Decker''s own transceiver — exposed signal.');

-- Matrix damage codes (supp. / core).
INSERT OR IGNORE INTO damage_codes
  (code, level, box_count, description)
VALUES
  ('L', 'Light',    1, 'Light damage — cosmetic static.'),
  ('M', 'Moderate', 3, 'Moderate damage — reduced performance.'),
  ('S', 'Serious',  6, 'Serious damage — hard wound modifier.'),
  ('D', 'Deadly',   10,'Deadly damage — deck crashed / decker knocked offline.');

-- System colour bands (SR3 core p.205).
INSERT OR IGNORE INTO system_colors
  (color, min_rating, max_rating, typical_use)
VALUES
  ('Blue',        1,  3, 'Public hosts, low-security commercial nodes.'),
  ('Green',       4,  6, 'Corporate offices, mid-size businesses.'),
  ('Orange',      7,  9, 'Restricted corp R&D, government nodes, secure utilities.'),
  ('Red',        10, 12, 'Military, black-ops, high-threat corporate nodes.'),
  ('Black',      13, 15, 'Matrix supplement — ultra-secret, Black IC by default.'),
  ('Ultraviolet',16, 20, 'UV hosts — full-immersion reality, supplement p.48.');

-- Scenarios — quick-start presets for the Connect tab.
INSERT OR IGNORE INTO scenarios
  (id, name, description, host_template_id, entry_ltg_name, entry_ltg_color, entry_ltg_rating, default_jackpoint_name, default_jackpoint_type, default_jackpoint_value)
VALUES
  (1, 'Quick job: Neighborhood BBS',      'Neighborhood-level decking job against Neighborhood BBS. Short run, low risk.',             1, 'Seattle LTG',       'Green',  4, 'Public Terminal',        'Hardwired', 3),
  (2, 'Corporate run: Corp Office Node',  'Mid-security corporate extraction — Corp Office Node. Traverse an RTG if you want a cleaner datatrail.', 2, 'Seattle LTG', 'Green',  5, 'Private Hardline',       'Hardwired', 5),
  (3, 'High-risk run: Aztechnology R&D',  'Restricted research node — Aztechnology R&D. Bring Sleaze, Attack, and a spare Deception.',   3, 'Restricted LTG',    'Orange', 7, 'Datajack (High-End)',    'Datajack',  6),
  (4, 'Black operation: Ares Military Grid', 'Military-grade node — Ares Military Grid. Expect lethal Black IC on the sheaf.',          4, 'Restricted LTG',    'Red',    9, 'Datajack (High-End)',    'Datajack',  6);

-- Canonical grids (SR3 core p.202–203, Matrix supp. p.46–48).
-- RTG sample list from Matrix supp. p.160–161.
INSERT OR IGNORE INTO grids
  (name, scope, color, security_rating, connection_type)
VALUES
  -- LTGs
  ('Seattle LTG',                'Ltg',  'Green',  4, 'Wirecom'),
  ('California Free State LTG',  'Ltg',  'Green',  5, 'Wirecom'),
  ('Denver LTG',                 'Ltg',  'Orange', 6, 'Wirecom'),
  ('Restricted LTG',             'Ltg',  'Orange', 7, 'Wirecom'),

  -- North American RTGs
  ('UCAS RTG',                   'Rtg',  'Orange', 7, 'Wirecom'),
  ('PCC RTG',                    'Rtg',  'Orange', 7, 'Wirecom'),
  ('CAS RTG',                    'Rtg',  'Orange', 8, 'Wirecom'),
  ('California Free State RTG',  'Rtg',  'Green',  5, 'Wirecom'),
  ('CFS North RTG',              'Rtg',  'Green',  5, 'Wirecom'),
  ('CFS South RTG',              'Rtg',  'Green',  6, 'Wirecom'),
  ('CAS Central RTG',            'Rtg',  'Green',  6, 'Wirecom'),
  ('CAS Gulf RTG',               'Rtg',  'Green',  6, 'Wirecom'),
  ('CAS Seaboard RTG',           'Rtg',  'Green',  6, 'Wirecom'),
  ('CAS Texas RTG',              'Rtg',  'Green',  7, 'Wirecom'),
  ('Denver RTG',                 'Rtg',  'Orange', 8, 'Wirecom'),
  ('Algonkian-Manitou RTG',      'Rtg',  'Green',  6, 'Wirecom'),
  ('Athabascan RTG',             'Rtg',  'Green',  6, 'Wirecom'),
  ('Pueblo Council RTG',         'Rtg',  'Green',  6, 'Wirecom'),
  ('Salish-Shidhe RTG',          'Rtg',  'Green',  6, 'Wirecom'),
  ('Sioux Nation RTG',           'Rtg',  'Green',  7, 'Wirecom'),
  ('Trans-Polar Aleut RTG',      'Rtg',  'Orange', 8, 'Wirecom'),
  ('Ute Nation RTG',             'Rtg',  'Green',  6, 'Wirecom'),
  ('Quebec RTG',                 'Rtg',  'Green',  6, 'Wirecom'),
  ('Tir Tairngire RTG',          'Rtg',  'Green',  7, 'Wirecom'),
  ('Tsimshian RTG',              'Rtg',  'Orange', 7, 'Wirecom'),
  ('UCAS Midwest RTG',           'Rtg',  'Green',  6, 'Wirecom'),
  ('UCAS Northeast RTG',         'Rtg',  'Green',  6, 'Wirecom'),
  ('UCAS North Central RTG',     'Rtg',  'Green',  6, 'Wirecom'),
  ('UCAS Seattle RTG',           'Rtg',  'Green',  6, 'Wirecom'),
  ('UCAS South RTG',             'Rtg',  'Green',  6, 'Wirecom'),
  ('UCAS West RTG',              'Rtg',  'Green',  6, 'Wirecom'),

  -- African and Asian RTGs
  ('Asante Nation RTG',          'Rtg',  'Green',  6, 'Wirecom'),
  ('Baule Empire RTG',           'Rtg',  'Green',  6, 'Wirecom'),
  ('Canton Confederation RTG',   'Rtg',  'Green',  6, 'Wirecom'),
  ('Free City of Kronstadt RTG', 'Rtg',  'Blue',   4, 'Wirecom'),
  ('Guangxi RTG',                'Rtg',  'Orange', 7, 'Wirecom'),
  ('Hong Kong RTG',              'Rtg',  'Green',  5, 'Wirecom'),
  ('Korea RTG',                  'Rtg',  'Green',  6, 'Wirecom'),
  ('Manchuria RTG',              'Rtg',  'Green',  6, 'Wirecom'),
  ('Russia RTG',                 'Rtg',  'Orange', 7, 'Wirecom'),
  ('Russia East RTG',            'Rtg',  'Orange', 7, 'Wirecom'),
  ('Russia Moscow RTG',          'Rtg',  'Orange', 8, 'Wirecom'),
  ('Russia Siberia RTG',         'Rtg',  'Green',  6, 'Wirecom'),
  ('Russia Vladivostok RTG',     'Rtg',  'Green',  6, 'Wirecom'),
  ('Yakut RTG',                  'Rtg',  'Orange', 7, 'Wirecom'),

  -- Central/South American RTGs
  ('Amazonia RTG',               'Rtg',  'Green',  9, 'Wirecom'),
  ('Amazonia Central RTG',       'Rtg',  'Green',  6, 'Wirecom'),
  ('Amazonia North RTG',         'Rtg',  'Green',  9, 'Wirecom'),
  ('Amazonia South RTG',         'Rtg',  'Green',  4, 'Wirecom'),
  ('Venezuela RTG',              'Rtg',  'Green',  4, 'Wirecom'),
  ('Aztlan RTG',                 'Rtg',  'Orange', 8, 'Wirecom'),
  ('Aztlan Baja RTG',            'Rtg',  'Orange', 8, 'Wirecom'),
  ('Aztlan Central RTG',         'Rtg',  'Orange', 9, 'Wirecom'),
  ('Aztlan North RTG',           'Rtg',  'Orange', 9, 'Wirecom'),
  ('Aztlan South RTG',           'Rtg',  'Orange', 8, 'Wirecom'),
  ('Aztlan Yucatan RTG',         'Rtg',  'Orange', 7, 'Wirecom'),
  ('Caribbean League RTG',       'Rtg',  'Green',  3, 'Wirecom'),
  ('Bermuda RTG',                'Rtg',  'Green',  6, 'Wirecom'),
  ('Cuba RTG',                   'Rtg',  'Green',  6, 'Wirecom'),
  ('Grenada RTG',                'Rtg',  'Green',  6, 'Wirecom'),
  ('Jamaica RTG',                'Rtg',  'Green',  6, 'Wirecom'),
  ('South Florida RTG',          'Rtg',  'Green',  6, 'Wirecom'),
  ('Virgin Islands RTG',         'Rtg',  'Green',  6, 'Wirecom'),
  ('Peru RTG',                   'Rtg',  'Green',  4, 'Wirecom'),

  -- European RTGs
  ('Allied German States RTG',   'Rtg',  'Green',  6, 'Wirecom'),
  ('Badensian Palatinate RTG',   'Rtg',  'Green',  6, 'Wirecom'),
  ('Bavaria RTG',                'Rtg',  'Green',  6, 'Wirecom'),
  ('Berlin RTG',                 'Rtg',  'Green',  6, 'Wirecom'),
  ('Brandenburg RTG',            'Rtg',  'Green',  6, 'Wirecom'),
  ('Duchy of Pomorya RTG',       'Rtg',  'Green',  6, 'Wirecom'),
  ('Franconia RTG',              'Rtg',  'Green',  6, 'Wirecom'),
  ('Free City of Hamburg RTG',   'Rtg',  'Green',  6, 'Wirecom'),
  ('Greater Frankfurt RTG',      'Rtg',  'Green',  6, 'Wirecom'),
  ('Hessen-Nassau RTG',          'Rtg',  'Green',  6, 'Wirecom'),
  ('Marienbad Council RTG',      'Rtg',  'Green',  6, 'Wirecom'),
  ('North German League RTG',    'Rtg',  'Green',  6, 'Wirecom'),
  ('Northrhine-Ruhr RTG',        'Rtg',  'Green',  6, 'Wirecom'),
  ('Saxony RTG',                 'Rtg',  'Green',  6, 'Wirecom'),
  ('Thuringen RTG',              'Rtg',  'Green',  6, 'Wirecom'),
  ('Troll Kingdom Black Forest', 'Rtg',  'Green',  6, 'Wirecom'),
  ('Westphalia RTG',             'Rtg',  'Green',  6, 'Wirecom'),
  ('Westrhine-Luxembourg RTG',   'Rtg',  'Green',  6, 'Wirecom'),
  ('Wurttemberg RTG',            'Rtg',  'Green',  6, 'Wirecom'),
  ('Austria RTG',                'Rtg',  'Green',  6, 'Wirecom'),
  ('Austria Central RTG',        'Rtg',  'Green',  6, 'Wirecom'),
  ('Austria West RTG',           'Rtg',  'Green',  6, 'Wirecom'),
  ('Free State of Konigsberg RTG','Rtg', 'Green',  6, 'Wirecom'),
  ('Great Britain RTG',          'Rtg',  'Green',  6, 'Wirecom'),
  ('Portugal RTG',               'Rtg',  'Green',  6, 'Wirecom'),
  ('Swiss Confederation RTG',    'Rtg',  'Green',  6, 'Wirecom'),
  ('Swiss-French Confederation RTG','Rtg','Green', 6, 'Wirecom'),
  ('Tir na nOg RTG',             'Rtg',  'Green',  6, 'Wirecom'),
  ('United Netherlands RTG',     'Rtg',  'Green',  6, 'Wirecom'),
  ('Vatican City RTG',           'Rtg',  'Green',  6, 'Wirecom'),

  -- Satellite Constellation RTGs
  ('Angel SatCom',               'Rtg',  'Orange', 10, 'Satcom'),
  ('Ares SkyFire',               'Rtg',  'Red',    11, 'Satcom'),
  ('FreeSat',                    'Rtg',  'Green',  6,  'Satcom'),
  ('NewsNet SatNet',             'Rtg',  'Green',  9,  'Satcom'),
  ('Nova Teledyne',              'Rtg',  'Red',    11, 'Satcom'),
  ('Orbital Dynamix',            'Rtg',  'Red',    12, 'Satcom'),
  ('Protocol',                   'Rtg',  'Red',    10, 'Satcom'),
  ('Renraku GlobalLink',         'Rtg',  'Red',    11, 'Satcom'),
  ('TriCom Global',              'Rtg',  'Orange', 10, 'Satcom'),
  ('Tricom Prime',               'Rtg',  'Red',    12, 'Satcom'),
  ('UCAS Skylink',               'Rtg',  'Orange', 9,  'Satcom'),

  -- PLTGs
  ('Private PLTG',               'Pltg', 'Red',   10, 'Wirecom');

-- Bump the schema version stamp.
DELETE FROM schema_version;
INSERT INTO schema_version(version) VALUES (6);
