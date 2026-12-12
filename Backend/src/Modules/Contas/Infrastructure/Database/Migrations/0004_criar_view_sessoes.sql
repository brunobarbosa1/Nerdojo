CREATE VIEW contas.v_sessoes AS
SELECT credencial.id AS conta_id,
       encode(sha256(convert_to(credencial.security_stamp, 'UTF8')), 'hex') AS versao
FROM contas.credenciais AS credencial;
