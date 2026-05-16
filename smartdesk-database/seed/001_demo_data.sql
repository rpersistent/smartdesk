INSERT INTO Users (UserName, DisplayName, Email, Role)
VALUES
    ('ravi', 'Ravi Gupta', 'ravi@example.com', 'Support Lead'),
    ('rishika', 'Rishika Sharma', 'rishika@example.com', 'AI Engineer'),
    ('ananya', 'Ananya Rao', 'ananya@example.com', 'Support Agent');

INSERT INTO KnowledgeBase (Id, Title, Category, Content, CreatedAt)
VALUES
    (NEWID(), 'Password reset checklist', 'Authentication', 'Check lockout state, reset history, MFA prompts, and identity provider sync.', SYSDATETIMEOFFSET()),
    (NEWID(), 'VPN diagnostics', 'Network', 'Collect VPN logs, gateway, client version, network name, and disconnect timestamp.', SYSDATETIMEOFFSET()),
    (NEWID(), 'CRM role matrix', 'Access Management', 'Verify manager approval and provision least-privilege CRM access.', SYSDATETIMEOFFSET());
