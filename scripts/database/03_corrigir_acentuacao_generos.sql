-- Corrige apenas os dois valores iniciais importados com codificacao duplicada.
-- Literais hexadecimais UTF-8 tornam a correcao independente do charset do cliente.
USE retrogames_individual;
UPDATE tb_genero SET no_genero = CONVERT(0x41C3A7C3A36F USING utf8mb4)
WHERE co_seq_genero = 7 AND HEX(no_genero) = '41C383C2A7C383C2A36F';
UPDATE tb_genero SET no_genero = CONVERT(0x457374726174C3A9676961 USING utf8mb4)
WHERE co_seq_genero = 8 AND HEX(no_genero) = '457374726174C383C2A9676961';
