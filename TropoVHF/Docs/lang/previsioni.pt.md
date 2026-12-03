# Manual de previsão

> Tradução automática do italiano: em caso de dúvida, o guia italiano é válido.

A guia Previsão calcula por si só a propagação do troposfer: um mapa do índice na área visível e o sinal fornecido entre sua estação e um correspondente. Este manual descreve todos os dados, como é calculado e de que fonte vem. Os números entre parênteses rectos referem-se às fontes na parte inferior; no programa, cada dado dos resultados tem um cômico (simbolo i) com a mesma fonte e a referência ao parágrafo.

## 1. O que ele faz e o que ele faz

A predição dos perfis verticais de temperatura e umidade do modelo GFS [1, 2] deriva da reatividade da camada de ar por camada e estima quanto o sinal ganha em relação a uma atmosfera normal. No caminho adiciona o solo real (Copernicus GLO-30 [3]), difração, troposcatter, dutos e ruído receptor.

Não é uma medida: é uma estimativa feita em um modelo meteorológico com níveis distantes centenas de metros. Ele serve para comparar situações (hoje melhor do que ontem, 70 cm melhor do que 2 m, este tratamento melhor do que isso), para não garantir uma conexão. O parágrafo 14 explica como coletar evidências para validá-lo.


> "A proibição não pode ser generalizada, mas estudada em relação à morfologia local. »
> — Volker Grassmann, DF5AI, comunicado por Flavio Egano, IK3XTV (propagação em 2 metros)

É o princípio que orienta o cálculo ponto-ponto: cada rota é calculada em seu solo, com seus horizontes, seu mar e seus relevos; o mapa dá o quadro geral, trata a resposta.

## 2. Comandos de idioma

- Banda: 144, 222, 432, 1296 ou 2320 MHz (222 e 2320 a partir de 1.5.0). Mapa e cálculo usam a banda escolhida. Os 222 MHz são uma banda única da Região 2 (América). Em 2320 MHz o ganho da antena é o de um yagi enquanto o boom indicado (formula DL6WU): para uma parábola você coloca o boom que dá o mesmo ganho.
- Agora: o cursor move a previsão de agora até 72 horas à frente, dentro de 3 horas.
- Atualizar previsão (zona visível): baixe os perfis GFS em uma grade de no máximo 240 pontos cobrindo o mapa visível. O passo da grade (0,5° ou mais) depende da ampliação.
- Parar: interromper um download ou cálculo.
- Detalhes para mostrar (painel direito do mapa): três níveis, Essencial, Normal e Completo, ligue um grupo de caixas; cada caixa pode então mudar à mão. As caixas estão em três grupos:
  - No mapa: isolinee del Gain, também 3-7 dB (tratamento), isobare, inversão térmica, sinais meteorológicos S ↓ ↑, ganho/pressão de correlação, zona de visão direta (parágrafos 4, 5, 7 e 9 bis). As cores ficam sempre.
  - No cálculo do sinal: todas as linhas do cálculo, perfil plano da Terra, log de cálculo e log de arquivo detalhado.
  - Correções e dados ao vivo: correções meteorológicas (Misme, subsidência), contraste ar-marinho, tempo em profundidade (ICON/AROME, METAR), probabilidade de conduíte em ganho (prova), mídia com pontos (corridoi), APRS 2 m saltos e LoRa, além da montanha sem perdas (parágrafos 4 bis, 9 bis, 9 quater, 9 quinquies, 9 sexies e 10 bis).
  - Essential detém apenas isolinas, clima e correções de mídia com pontos; Normal adiciona isobare, inversão, sinais meteorológicos, visão direta, terra plana, ar-mar e APRS; Completo liga-lo. O nível só muda o que você vê e as correções entram: os cálculos permanecem os mesmos.
- Fonte de dados e caso histórico: de onde vêm os perfis e que dia você olha (parágrafos 3 bis e 3 ter).
- Minha estação e o correspondente: localizador, antenas, energia, cabos, ruído (parágrafos 7 e 12).
- Calcular o sinal e a cobertura em óptica: os dois cálculos no solo (parágrafos 8–13).
- Registro de cálculos: cada passo com os números usados, também no arquivo Data/ forecast-calcoli.log.

## 3. De dados GFS para perfil

Para cada ponto da grade e a cada hora lemos a pressão no solo, temperatura e umidade a 2 m, o vento a 10 m, a altura da camada limite, o CAPE e temperatura e umidade relativa a 1000, 975, 950, 925, 900, 850, 800, 700, 600 e 500 hPa. De 1.3.0 você também pode ler o vento a 850 hPa e a velocidade vertical a 850 e 700 hPa (pará 9 bis).

Os níveis são calculados com a fórmula ipsométrica e a temperatura virtual; os níveis abaixo do solo são escassos. Para cada nível:

- N = 77,6/T · (P + 4810·e/T), com T em kelvin, P e em hPa, e pela pressão de saturação da ITU-R P.453-14, eq. 9, com o fator de correção da FE (recontrolado no texto oficial) [4].
- M = N + 157·h, com h em km: a reactividade modificada. Onde o M sobe há uma conduta.

## 3 bis. Fonte de dados

O menu Fonte de Dados escolhe de onde vêm os perfis:

- Automático (recomendado): GFS primeiro do NOMADS [14], o serviço NOAA que distribui o modelo: para cada momento o programa pede dois recortes da área no formato GRIB2 e lê-los de si mesmo; NOMADS não tem limite diário, apenas um por minuto que o programa respeita. Com grades largas (de 0,5° para cima) usar arquivos a 0,5° ou 1o a cada 3 horas, muito mais leve. Os pontos que o NOMADS não dá, ou todos se o NOMADS não responder, perguntam ao Open-Meteo [2]. As duas fontes dão o mesmo modelo e a mesma execução, para que você possa misturar na mesma grade.
- GFS de Open-Meteo: apenas Open-Meteo, como em 1.2 (no limite por minuto é esperado).
- GFS de NOAA NOMADS: apenas NÓMADS. Mais lento para baixar (dois arquivos por hora, meio segundo entre um pedido e o outro para não exceder o limite NOAA), mas não consome o limite Open-Meteo.
- ICON-EU (DWD) e ECMWF IFS 0,25°, de Open-Meteo: modelos diferentes do GFS, que se aplicam em toda a grade e para as rotas. Eles não se misturam com o GFS: comparar dois modelos ao mesmo tempo é uma maneira simples de ver como a previsão é incerta. ICON-UE cobre apenas a Europa; ECMWF não tem todos os níveis de pressão GFS (o salto de níveis em falta) e pode não ter a camada limite.

A fonte usada é escrita na linha de status e na primeira linha dos resultados (Data Source), com quantos pontos vieram de cada serviço e quantos do cache. A cache do disco é separada por modelo.

## 3 ter. Casos históricos

O menu Caso Histórico revisa uma abertura documentada com as previsões GFS do arquivo Open-Meteo [15]: o mapa se move para a área do caso, a banda se configura e o cursor de tempo sai do primeiro dia do caso. Ao pressionar Update previne que você baixe os perfis daqueles dias; o cálculo do sinal funciona como para a previsão atual. Serve para comparar o modelo com o que realmente aconteceu.

O primeiro caso é o de 14-15 de agosto de 2022, dito no QST (novembro de 2022, "The World Above 50 MHz" [23]): uma abertura sob uma alta pressão entre Manitoba e Kansas/Missouri, de 144 a 1296 MHz quase tudo em FT8, com o registro canadense em 10 GHz de 1228,56 km em Q65 e sinaliza até 1941 km. A segunda é a abertura entre 29 de dezembro de 2021 e 2 de janeiro de 2022 sobre o Tirreno e o Mediterrâneo ocidental em 144 MHz, a partir dos relatórios do IC8TEM: primeiras aberturas em 29 (até 737 km), mais ampla em 31 ( IT9GSF – EB5EA 1217 km), grande abertura em 1 de janeiro entre Itália, Sicília e Espanha. Para casos mais antigos (por exemplo, Setembro de 2000) o arquivo Open-Meteo não tem dados. No arquivo falta a altura da camada limite: lá sua correção não se aplica.

## 4. O índice e as cores

Para cada camada entre dois níveis, o programa compara a queda de N com os limiares da tabela 6.5 de Bean e Dutton [5]: por exemplo, entre 1000 e 850 hPa uma diminuição de até 60 N/km é normal, mais de 100 N/km é super-refração. Uma camada super-refrativa vale 10 a 15 dB de ganho; um conduíte que aprisiona a banda de 20 a 25 dB, de acordo com o déficit de M. Vento forte no solo, camada de alto limite e CAPE alto reduzem o ganho, pois removem ou quebram as camadas [5, § 4.4].

A cor é o ganho estimado em dB, com uma escala fixa igual em todos os temas:

| Ganho | Cor | Significado |
| Menos de 7 dB | Ninguém. | atmosfera quase normal |
| 7–10 dB | azul | gradiente sobre o normal |
| 10–13 dB | Verde | camada super-refractiva |
| 13–16 dB | amarelo | camada forte, mas sem canal para banda |
| 16-18,5 dB | laranja | camada muito forte ou ducto muito fino |
| 18,5–21 dB | vermelho | Banda de Trapagem de Condutos |
| a partir de 21 dB | Roxo | Ducto forte e profundo |

Com a caixa de exibição também 3-7 dB zonas entre 3 e 7 dB, onde algo está sendo formado, mas permanece sob a escala, você pode ver com uma retenção cinza claro; cores não mudam. Um painel pontilhado delimita a área coberta por sua própria previsão e mostra o ganho máximo visível: se abaixo de 7 dB o mapa permanece sem cores porque a atmosfera é quase normal, não porque os dados estão faltando. Durante o download de um novo clique na previsão de atualização não interrompê-lo; para pará-lo lá é Stop.

As cores são opacas para 82%, então o fundo do tema apenas as muda. A grade do localizador e nomes quadrados são projetados sobre as cores. Onde sua previsão não está lá, mas Hepburn ou F5LEN dar 5 ou mais cartas de xadrez aparecem com a cor dessa fonte.

O mapa julga cada ponto sozinho. O cálculo do sinal, em vez disso, controla que a camada é contínua ao longo da rota (parágrafo 9): uma rota que cruza muito amarelo pode dar menos do que o mapa faz você pensar.

## 4 bis. Previsão média para os comerciais: corredores (a partir de 1.3.3)

Critérios do Autor: um link sozinho nunca deve desenhar um conduíte. Uma recepção isolada e curta pode ser a dispersão de um avião em trânsito (o pacote APRS é muito curto), uma abertura de alguns minutos ou um erro, e daria "drop-condut" eles enganam. O programa reconhece um corredor quando, na mesma banda:

- pelo menos 3 pares de estações independentes (sem estação partilhada) em rotas de, pelo menos, 300 km;
- As rotas são paralelas: azimut a ±15°, pontos médios a 150 km do eixo comum;
- todos nos últimos 30 minutos, com o feixe a repetir à distância de pelo menos 10 minutos (persistência);
- Para a ARS, um salto só conta se o mesmo salto for repetido;
- de 1.3.4, as rotas acima de 1500 km contam apenas se o feixe vem de pelo menos duas fontes diferentes (por exemplo PSKReporter e um cluster): de uma única fonte, para essas distâncias em 2 m, são mais frequentemente EME, meteoro de dispersão ou localizadores errados do que tropo.
- de 1.3.4, não contam as estações "a raios": quem na última hora tem pelo menos 5 correspondentes mais de 1000 km espalhados por um ventilador de pelo menos 150°. Em 2 m o trope é direcional; um receptor que "livre" juntos Israel, Portugal, Inglaterra e Itália de 2000-3700 km, muitas vezes com sinais positivos, tem quase certamente a frequência configurada mal. No arquivo 17–22/11/2026 I5MZY 72% do alojamento em 2 m mais de 1000 km vieram de estações assim; em 22/11 às 10:53 UTC foram OH6HLH, OZ1ITS, F4LUK, OM8ABC e SP2JLR, e com o filtro o corredor mais longo desce de 2175 km (regile 1.3.3) para 615 km.

Fontes: pontos de cluster (não aqueles marcados AS/ACS), PSKReporter via MQTT, seus QSOs e WSJT-X/JTDX/MSHV decodificações, e APRS salta em 2 m e LoRa 433/868 MHz.

APRS: 2 m e LoRa. O programa APRS-IS somente leitura (rota. aprs2.net, filtro na Europa) e extrai saltos de rádio entre estações de localização conhecidas (sorgente → digipeater → IGate), como o mapa VHF de DXView e APRS PropView (RF-YVY, Apache 2.0). Três faixas valem: 2 m, LoRa 433 MHz (corredores de banda 432) e LoRa 868 MHz (corridoi que contam para 1296: uma conduta que traz os 868 MHz também as frequências mais altas). A banda vem do LoRa tocall (lista aprs-deviceid) e das frequências ou palavras no comentário; um salto só é válido entre duas estações da mesma banda.

O ponto delicado são os repetidores ativos: um sinal recebido a 500 km pode ser chegado com dois ou três relés digipeater. Um salto conta, portanto, apenas se estiver entre dois transmissores reais e consecutivos:

- o caminho deve ser traçado: cada digipeater que tenha retransmitido colocou o seu nome, e o salto é medido entre um e o seguinte; um apelido usado sem nominativo (WIDE1*, WIDE2*, alias regional) quebra a cadeia e esse trecho não conta;
- retransmissões ocultas: o programa recorda o caminho que cada fonte normalmente pede (por exemplo, WIDE2-2). Se um pacote vem com um salto em menos (WIDE2-1) e nenhum nominativo explica, um digipeater retransmitiu sem rastrear e o pacote é descartado; as fontes nunca vistas antes não contam;
- digipeater no meio da estrada: se entre as duas estações, mais ou menos na estrada, há um digipeater da mesma banda ativa nas últimas três horas, o salto é descartado, porque poderia ter retransmitido (é especialmente para o digipeater LoRa que retransmitir sem mudar o caminho);
- Pacotes não radioativos (qAC, qAX, TCPIP), operados pela internet por rádio de um IGate (terceiros), HF e frequências diferentes, estações a uma altitude superior a 1500 m (palloni, aeronaves) e saltos superiores a 1500 km.

Efeito no mapa (de 1.3.4). Ela apenas desenha a área onde o mínimo é garantido: uma faixa de ±60 km em torno da parte central de cada rota (de 15% a 85% de seu comprimento), não nas estações nas extremidades, onde o conduíte pode não estar lá. As bandas de todos os corredores são desenhadas juntas, em uma cor neutra (o texto) e semi-transparente: as sobreposições não são adicionadas, e a cor não é confundida com o roxo da escala (21 dB e além). Os rótulos (traços, distância média, ganho mínimo) são digitalizados uns com os outros; passando com o mouse em um rótulo as rotas do corredor aparecem.

Na área, e apenas perto do tempo atual (±90 minutos), a previsão não cai abaixo de um mínimo. O raciocínio é: se as estações realmente passarem, a propagação está lá, o que quer que o modelo meteorológico diga.

Porque as rotas curtas valem pouco (de 1.3.4). Em 2 m, entre 300 e 600 km, duas estações boas (cerca de cem watts, antenas, FT8 ou CW) conectam quase todos os dias, mesmo com a atmosfera normal, para troposcatter: o sinal difuso pelas pequenas irregularidades do ar no volume comum dos dois feixes. Três ou quatro pontos a 500 km dizem que a banda funciona como de costume, não que haja uma abertura: GEKO Magazine n. 69 ( IU3QEZ) estima para o troposcatter com 2×10 elementos fluindo de aproximadamente 440 km em SSB QRP, 510 km em SSB com 50 W, 600 km em CW QRP e 640 km em SSB com 500 W (fontes, onze voltas). Apenas mais de 600-700 km o troposcatter não é mais suficiente e uma série de conexões paralelas realmente indica um conduíte ou camada. Até 1.3.3 um corredor de 450-600 km aumentou a previsão para 9-12 dB, e o mapa mostrou uma melhoria que não estava lá.

O valor inicial vai então com a distância média das rotas:

- até 400 km: 3 dB;
- de 400 a 700 km: sal de forma linear de 3 a 10 dB (500 km → 5,3 dB; 600 km → 7,7 dB);
- de 700 a 900 km: de 10 a 16 dB; mais de 900 km permanece a 16 dB.

Sob o 7 dB, ou seja, sob o início da escala, o mínimo permanece que: o corredor é desenhado com o seu rótulo, vê-se que a banda funciona, mas as cores do mapa não mudam (com a caixa Mostrar também 3-7 dB aparece o descolamento cinza). Acima dos 7 dB o valor é pesado, metade e metade, com o número de rotas independentes (3 rotas → 0,25; 6 ou mais → 1) e com a mediana S/N das relações (−20 dB → 0,5; 0 dB ou mais → 1; desconhecido, como nos pontos dos clusters, → 0,75), a partir de 7 dB.

A distância mínima permanece 300 km: elevando-o para 500 km também teria removido as verdadeiras aberturas de curto alcance (por exemplo, um conduíte no Tyrrhenian a 400 km, que é reconhecido pela previsão do tempo e sinais muito fortes mais do que a distância sozinho). No arquivo I5MZY, em 22/11/2026 às 10:53 UTC, com esta regra e o filtro de raios os corredores mais longos foram 615 km (7,7 dB) e 540 km (6,3 dB); com as regras de 1.3.3 chegou a 2175 km e 16 dB.

Até 1.3.3 o mínimo era válido em todo o rectângulo do corredor e dependia apenas da distância (de 10 dB para 300 km para 16 dB para 900 km): com muitos corredores longos juntos (por exemplo 22/11/2026, doze corredores até 2620 km) elevou quase toda a Europa para 16 dB.

As curvas de ganho já não desenham «gocce»: as ilhas menores de 220 km em todas as duas direções permanecem coloridas mas sem curva fechada, a menos que um corredor as confirme. Desliga com a "Previsão mediada pelos pontos".

## 4 ter. Sensores ao vivo: servidor web FM-DX e receptor AIS (a partir de 1.4)

Mais duas fontes de observações reais, que entram nos corredores da banda de 2 m e o julgamento da confiabilidade (§ 10 septies). Eles ligam e desligam na aba Detalhes da aba.

Webserver FM-DX. Muitos entusiastas da recepção remota em FM (88-108 MHz) manter um receptor conectado à internet com o programa grátis FM-DX Webserver (GPL-3.0); a lista pública é servers.fmdx.org [28]. Cada servidor diz, na página /api, a frequência sintonizada, o sinal em dBf e, se decodificado o RDS, o transmissor reconhecido por seu banco de dados. O programa:

- baixar a lista a cada 30 minutos e manter os 60 servidores online mais próximos a 1500 km do QTH;
- Interroga-os um de cada vez, distribuídos durante 3 minutos, com um tempo máximo de 8 segundos (nenhum servidor recebe mais de um pedido a cada 3 minutos);
- mantém uma recepção quando o transmissor é de 150 km ou mais e o sinal é de pelo menos 10 dBf; a posição do transmissor é derivada da do servidor, do azimute e da distância.

A faixa FM é inferior a 2 m, e os dutos que a transportam nem sempre carregam os 144 MHz; mas uma recepção FM a 300–600 km fora do horizonte é quase sempre tropo (ou, no verão, E esporádico, que a 100 MHz vem mais de 900 km: para isso além de 1500 km a regra dos corredores pede duas fontes diferentes, § 4 bis). No mapa as recepções são linhas roxas "FM n km"; na barra de status a contagem, com a lista na história em quadrinhos.

AIS do seu receptor. Os navios transmitem a sua posição a 161.975 e 162.025 MHz (ITU-R M.1371 [31]), quase a mesma frequência que 2 m. Um receptor AIS (AIS-catcher, rtl-ais, um receptor dedicado) que encaminha as frases NMEA! AIVDM em UDP na porta 10110 transforma cada navio em um sensor de conduíte: o programa decodifica mensagens de posição (tipos 1, 2, 3, 4, 18, 19 e 21, mesmo em múltiplos fragmentos) e compara a distância com o horizonte de rádio normal

```math
d_h = 4{,}12\,(\sqrt{h_{nave}} + \sqrt{h_{rx}})\ \text{km}
```

com a altura da antena do navio estimada a partir do tipo (20 m para os navios de carga, 30 m para os passageiros, 6 m para pesca e prazer, 10 m para os demais) e da antena do conjunto receptor (base 10 m). Um navio mais de 1,5 vezes o horizonte e mais de 50 km é uma recepção por conduta: aparece no mapa como uma linha azul do QTH com um rugido «AIS n km». É a mesma ideia do estudo CSIRO [10], que utilizou recepções AIS 162 MHz para verificar a predição de dutos GFS. É desligado básico: serve um receptor adequado.

AIS de estações costeiras norueguesas. Aqueles que não têm um receptor podem usar o fluxo aberto da Administração Costeira Norueguesa (Kystverket [32], licença NLOD, sem registro): as frases brutas de mais de 50 estações base ao longo da costa, apenas recepção do solo (o satélite está na parte fechada da rede). O programa descarta as mensagens retransmitidas pelos repetidores (indicador de repetição diferente de zero) e aprende a localização das estações base a partir de suas mensagens tipo 4. Se a frase carrega a identidade da estação receptora, a distância é medida a partir dela; caso contrário, da estação base mais próxima do navio, que é um limite inferior seguro: quem recebeu o navio era pelo menos essa distância. Com a antena das bases estimada em 300 m (muitos estão em alturas), uma nave com mais de 150 km e mais de 1,5 vezes o horizonte é uma recepção por conduíte; os pares base-nave entram nos corredores como as outras fontes. Cobre o Mar do Norte e o Mar da Noruega; para o Mediterrâneo não há código aberto com o receptor conhecido. É desligado porque é um fluxo contínuo de cerca de 3 kB/s.

## 5. Linhas opcionais e comparação com pressão e inversão

Curvas de ganho: linhas de 7, 10, 13, 16, 18,5 e 21 dB, as bordas da escala, desenhadas no campo suavizadas com o método de quadrados de marcha, com o rótulo em dB.

Isobare: pressão ao nível do mar a cada 4 hPa do mesmo GFS, à hora de previsão, com centros H e L.

Inversão térmica: curvas cobertas com a quantidade de ar a 925 ou 850 hPa é mais quente do que aquela a 2 m, a +1, +3, +5 e +8 °C.

Sob os controles uma linha dá a concordância do ganho com a pressão e com o reverso na área visível: o coeficiente de correlação de Pearson, de −1 a +1. Os dutos são frequentemente nascidos em anticiclones (o ar que cai calores e forma o inverso), portanto um acordo positivo com a pressão é normal; mas dentro do mesmo anticiclone o ganho muda muito entre mar, costa e montanhas. O inverso sozinho não é suficiente: dobrar as ondas apenas se acima do ar também é secador [5]. A linha serve para ver, agora por enquanto, qual das duas melhor explica as áreas coloridas. A mesma comparação está escrita no registro.

## 6. Potenciais gasodutos: duplo cálculo

Os níveis de GFS variam de 200 a 1000 m: uma inversão fina é espalhada e o modelo não vê a conduta. Se entre dois níveis a diminuição de N excede o normal (40 N/km), o ar é estável (gradiente térmico abaixo de 3 K/km) e acima é seco (taxa de umidade específica abaixo de 0,8), o programa considera um ducto potencial e calcula-o de duas maneiras:

- Cálculo A: toda a queda de excesso concentrada em 50 m.
- Cálculo B: a mesma diminuição distribuída na espessura típica das tubulações dessa área, retirada dos mapas climáticos da ITU-R P.453 [4] (terra ou alta).

Para o déficit e para o comprimento de onda máximo aprisionado o menor valor é mantido: é uma estimativa prudente.

Dados ITU-R P.453 são © ITU e podem ser usados para fins pessoais e não comerciais citando a fonte, mas não podem ser redistribuídos: por esta razão eles não estão no pacote do programa. Para ativar o cálculo B, basta baixar os mapas P.453 da UIT na aba: o programa, após mostrar as condições de uso, baixar o arquivo dos pipelines do site ITU (elevado e duct.zip) para o uso pessoal do usuário, extrair os arquivos em Data/ P453 e ligar o cálculo sem reiniciar. Alternativamente, eles baixam da página digital ITU-R Study Group 3 (itu.int, ITU-R Study Group 3, produtos digitais, P.453, dados de superfície e dados de dutos elevados) e colocam os sete arquivos S OCCUR. TXT, S THICK. TXT, STREEN. TXT, E OCCUR. TXT, base E. TXT, E THICK. TXT e E FORTE. TXT na pasta Data/ P453 ao lado do programa, em seguida, reinicie. Sem os arquivos o programa só usa o cálculo A e escreve-o na aba e no registro. A razão entre o déficit A e a intensidade típica P.453 é anomalia: quantas vezes o oleoduto de hoje é mais forte do que o normal.

## 7. Estações e Localizadores

O proprietário pode ter 4, 6, 8 ou 10 caracteres. Com 8 ou 10 caracteres, a posição é precisa e a parte do solo vem do Copernicus GLO-30: a altura da antena é suficiente do solo. Com 4 ou 6 caracteres o quadrado é muito grande: é melhor escrever a cota da antena no mar; se o programa permanecer 0 a estimativa com o solo SRTM no centro do quadrado mais a altura do solo e sinaliza-lo nos resultados. Para o correspondente a altura padrão é de 3 m do solo; com altitude no mar 0 o solo SRTM é usado mais altura.

## 8. Terra, difração e troposcatter

O perfil da rota é amostrado no Copernicus GLO-30 a cada 30 m (mais de 120 km de largura). O equivalente de raio da Terra é k = 157/(157 + ΔN), com ΔN o declínio de N no primeiro km dos perfis GFS ao longo da rota [6, 7].

Alívios próximos das estações (a partir de 1.3.2, critério do autor). P.452 paga o ângulo do horizonte linearmente, 0,573 dB por mrad: um alívio de algumas dezenas de metros a poucas centenas de metros da antena custa dezenas de dB, muito mais do que é observado. Por esta razão, os relevos a 20 km de cada estação podem somar até 6 dB: o ângulo do horizonte devido a eles é limitado ao dos relevos mais distantes mais 10,5 mrad. É válido para a sua estação e para o correspondente. A linha «Pertos relevos» diz quantos dBs decolaram.

Fonte de terra (a partir de 1.3.2). As quotas provêm de Copernicus DEM GLO-30 [3]: 1 segundo arco, o mar é 0 e a costa é clara. Até 1.3.1, o programa utilizava os terrenos "skadi" da AWS. Perto da costa, esses quadrados misturam o SSRTM com dados de fundo marinho de baixa resolução e espalham a parte da ilha no mar: ao redor de Capri, eles criam um anel fantasma de 80-100 m entre 0,5 e 1 km da costa. Em 21 de novembro de 2026 IC8TEM relatou um horizonte não existente para o noroeste; a comparação ponto a ponto com Copérnico confirmou-o (94 m no mar a noroeste de Marina Grande contra 0). Esse falso horizonte, de +2,6°, custou aproximadamente 26 dB de troposcatter para as estações costeiras. Os skadi panes permanecem apenas como uma reserva quando Copérnico não responde. Os quadros de Copernicus pesam 15-30 MB e descarregam apenas uma vez; os de apenas mar não existem e são 0.

- Espaço livre: Lfs = 92,44 + 20 log f(GHz) + 20 log d(km) [8].
- Difração: Método de Bullington no perfil real mais ITU-R P.452-16 § 4.2 [6] delta-Bullington correção esférica de terra, com ITU-R P.526 [9] perda esférica.
- Primeira zona de Fresnel: raio (λ·d1·d2/d); livre se o solo deixar pelo menos 0,6 do raio. Para cada obstáculo você verá o parâmetro v e perda J(ν) da borda da faca [9].
- No desenho do perfil, o raio direto é verde em visão óptica e vermelha se passa sob o solo ou sob a curvatura da terra; os pontos vermelhos são os obstáculos que invadem a 1a área de Fresnel (linha de tráfego). No mar o "ponto vermelho" na altitude 0 m não é uma montanha: é o mar que sobe para a curvatura. Passando com o mouse no raio ou em um ponto aparece um cômico com explicação e valores.
- Quando um alívio perto da antena fecha a direção (por exemplo, um horizonte de dezenas de graus), difração e troposcatter dão perdas de centenas de dB: acima de 300 dB o programa escreve "> 300 dB" e "direção fechada por um obstáculo vizinho", o sinal "< −230 dB" e as relações S/N "−60 dB". Nesse caso, é aconselhável olhar para «planta recomendada» e «Via monte».
- Troposcatter: ITU-R P.452-16 eq. 45 a 50% do tempo [6], com distância angular dos horizontes e N0 dos perfis.
- Sem tropo: soma dos poderes de difração e troposcatter, nunca sob o espaço livre.

## 8 bis. Troposcatter: quatro modelos e incerteza

Próximo ao P.452, o programa calcula o troposcatter com outros três modelos, assim como o programa TropoLink [16], e mostra sua diferença como incerteza:

- NBS TN101 § 9 [25] (a partir de 1.3.5), mediana: L = 30 log f − 20 log d + F(λd) − F0 + H0 + Lgp. F(λd) é a função de atenuação do anexo III nas suas formas analíticas (Ns 301) com a correcção para Ns, H0 a função de ganho de frequência de § 9.2: a 144 MHz, com antenas baixas em comprimentos de onda, a reflexão do solo apaga parcialmente o campo na parte inferior do volume comum e o sal de perda de 3–10 dB. Ns é o da hora perfis GFS, os horizontes e alturas eficazes vêm do perfil de Copernicus, Lgp = 0,07·e^(0,055(Gt+Gr))) é a perda de acoplamento de abertura. É a mesma forma que o ITM usa em seu interior, mas com a reatividade de hoje em vez da do clima. Ele testa em seções planas a 144 MHz com antenas a 20 m: dentro de 2-4 dB de ITM entre 150 e 900 km e cerca de 2 dB na forma simplificada 9.2b de TN101, que não tem H0.

- ITU-R P.617-5 [17], mediana: L = F + 22 log f + 35 log Δ + 17 log d + Lc, com f em MHz, Δ em mrad, d em km, F = 0,18· N0 ·e^(−hs/7,35) − 0,23·ΔN e Lc = 0,07·e^(0,055(Gt+Gr)). Normalmente N0 e ΔN são retirados dos mapas climáticos da ITU; aqui usamos a cada hora os perfis GFS ( N0 ·e^(−hs/7,35) é a reatividade ao solo, ΔN o declínio no primeiro km), assim também o troposcatter segue o tempo.
- RSGB VHF/UHF Handbook Formula, DL2FZN [18]: L = Lfs + 24,44 + 4,283 ln f + 0,06656 d. A inclinação com a distância é quase igual à do PROPBER (0,067 dB/km).

Volume comum (de 1.3.1): é o ponto onde os raios das duas estações se encontram, cada um inclinado para o seu ângulo de horizonte, em uma Terra de raio equivalente ae = k·6371 km. A partir do TX, o raio sobe como z = hTX + x· Quanto maior o volume, mais o ar é seco e rarefeito e menos se espalha: por esta razão mais de 800-1000 km o troposcatter se esgota. Nos resultados estão a partilha e posição da base, a reactividade, o gradiente e a humidade do GFS nessa altitude, e a distância equivalente de Bray (QST, Novembro 1961): cada grau de horizonte em mais ou menos 111 km de distância. Referência: a apresentação "Over the horizonte in VHF" pela IU3QEZ (GEKO Magazine n. 69).

A linha Troposcatter, outros modelos mostram as duas perdas e incerteza como metade da diferença entre o modelo mais otimista e o mais pessimista. São apenas comparações: a perda sem tropo permanece a de P.452.

## 8 ter. troposcatter tarde sobre alívios (de 1.3.4)

IK3XTV, de Thiene ( JN55, com os Alpes a 10 km), trabalha nas tardes de verão sul da Alemanha a 400–500 km, sem visuais, com sinais fortes, mas com evanescência rápida e profunda; o autor atribuiu-os a "células convectivas alinhadas como um trem lento". A observação é confirmada; a explicação adotada no programa é outra, fisicamente mais sólida.

À tarde, o sol agita o ar sobre os relevos e a camada limite sobe para 2-3 km. Em seu topo, o ar úmido abaixo encontra o ar seco acima: lá a turbulência do índice de refração (o tamanho que governa o troposcatter) é máxima. Quando esse topo atinge o volume comum da rota, que em 400–500 km é de cerca de 2–3 km, o troposcatter é reforçado. Isto explica o tempo da tarde, alta pressão (silêncio cilíndrico, aquecimento forte) e evanescência rápida, típico de difusão e não dos dutos. As células convectivas não atuam como lentes: produzem turbulência, e é a turbulência no topo da camada reeditada que espalha o sinal.

Consequências das previsões de leitura:

- na terra, a primeira tarde é o pior momento para as condutas baixas e camadas, mas não para o troposcatter além das montanhas: as duas coisas são lidas separadamente;
- o programa já tem os dois dados que servem, a altura da camada limite fornecida pelo modelo e a participação do volume comum da rota (registro "volume comum" nos resultados): quando eles estão próximos, uma rota de montanha da tarde pode ir melhor do que o cálculo em atmosfera normal;
- a partir de 1.3.4 o cálculo ponto-ponto leva em consideração: se o volume comum está sobre a terra, ao longo da rota há relevos de pelo menos 800 m, o sol está acima de 15° e a camada limite excede 800 m, e o topo da camada remodelando (taxa do solo modelo + altura da camada limite) está dentro de 500 m da base do volume comum, o troposcatter ganha 3 dB; entre 500 e 1000 m o ganho linear cai para zero. A linha "Troposcatter tarde". Com neve ao longo da rota (pelo menos 10 cm sobre o solo de acordo com o modelo, variável de profundidade de neve de Open-Meteo ou SNOD do GFS de NOMADS) o reforço não se aplica: sobre a neve o solo permanece frio e a camada em forma não cresce. O valor de 3 dB é temporário e deve ser calibrado com conexões reais; desliga com correções meteorológicas.

Fontes: observações de F. Egano IK3XTV (Radio Rivista e www.qsl.net/ik3xtv, «Propagazione sulle 2 metri», «Celle convettive», «Troposcatter over the Alps», fontes § 13.

## 9. A camada fundadora ao longo da rota

É o coração do cálculo do sinal. Ao longo da rota, os perfis GFS são tomados a cada cerca de 25 km. Para cada camada de pressão, o estiramento mais longo em que a mesma camada está presente em pontos consecutivos; contagem como ducto apenas camadas grossas pelo menos 40 m [10]. Medim:

- continuidade: desde que km até que km, e a fracção da rota;
- topo e base, e inclinação em m/km;
- solo dentro da camada: o km em que as montanhas se elevam acima da base;
- terra coberta: no mar o conduíte é quase sempre, decide o trecho de terra [10]. Se a terra exceder 10% da rota, a fração utilizada é o mínimo entre continuidade e cobertura.

O ganho de trope é o ganho da camada para a fração utilizada. Se mais da metade dos perfis forem sub-refrativos, o ganho é negativo.

## 9 bis. Correcções meteorológicas: estabilidade, subsídio, greve

A partir de 1.3.0 o perfil também fornece três informações meteorológicas, que podem ser vistas no registo (recuperar «estabilidade (Misme)»), na linha do Meteo ao longo da rota dos resultados e, com a caixa do Meteo Segni, no mapa.

- Estabilidade do Misme [5, capítulo 6]. O misme liga o campo para além do horizonte a um parâmetro composto: M = a·(ge − 40 + b·ΔW), com a = 0,5 dB por N/km, o gradiente equivalente ge e a estabilidade térmica ΔW, o trabalho para elevar o ar de 1 km. O programa calcula ΔW = g·∫(ω −. O termo adicionado ao ganho é 0,07 dB para J/kg além do padrão, limitado entre −4 e +6 dB, e conta apenas onde nenhum conduíte prende a banda (o gradiente já está no índice Bean e Dutton). A calibração é temporária: deve ser verificada com as razões (ponto 14).
- Subsidence e uphill ar [19]. Moler e Holden, em rotas de 125-305 km para o mar em 1365 e 9380 MHz, encontraram o maior sinal de cerca de 2,5 dB em média com o ar descendo que com o ar subindo, e em um caso um reforço de cerca de 20 dB por 3 horas no início do subsídio, seguido de uma diminuição de 22 dB quando o ar voltou a convergir. O GFS dá a velocidade vertical para 850 e 700 hPa. Se em ambos os níveis o ar cair mais de 1 cm/s e houver uma queda inversa ou acentuada no índice de refração potencial K (N relatado adiabaticamente para 1000 hPa, que destaca o ar seco e quente caído do topo [5]), 1,5 dB é adicionado; se o ar sobe mais de 5 cm/s, eles decolam 2.
- Scirocco [20]. Ar quente e seco do Saara sobre o ar marinho mais fresco dá inversões muito fortes do Mediterrâneo oriental para Gibraltar. O sinal S aparece onde a 850 hPa o vento vem de 100–200° com pelo menos 7 m/s e a temperatura é de pelo menos 16 °C, no Mediterrâneo. É apenas uma indicação: o ganho decide as camadas do perfil.

Sem um conduíte que aprisiona a banda o ganho total não excede 16 dB, o final do amarelo: as correções tornam mais evidentes as camadas fortes, mas não as passam por dutos (vermelho e roxo permanecem para os dutos).

- Persistência (de 1.3.1). As maiores aberturas vêm após bons dias de alta pressão (VHF/UHF DX Book; Biancomano e Leyshon 1998, regra de 12 horas; os relatórios de 29/12/2021–2/1/2022 crescem do primeiro para o quarto dia). Para cada célula o programa conta as horas das 24 anteriores com ganho de pelo menos 13 dB e soma até 2 dB na proporção, apenas quando o ganho já é de pelo menos 10 dB. O cálculo do sinal utiliza a média ao longo da rota.

Como ler os sinais no mapa (Alterar sinais meteorológicos; de 1.3.2 o símbolo é grande duplo e passar com o mouse sobre um sinal aparece um cômico com a explicação e os valores da célula):

| Assinar | Cor | O que significa isso? | Efeito no tropo |
|---|---|---|---|
|  ↓  | Verde | subsidência: gotas de ar (anticiclona), calores para compressão e seca, fortalece o inverso e mantém firme | favorável, +1,5 dB |
|  ↑  | vermelho | ar ascendente (frente, baixa pressão, convecção): mistura camadas baixas e quebra inversões e condutas | desfavorável, −2 dB |
|  S  | laranja | Xarope: ar quente e seco do Saara sobre ar fresco do mar | pista favorável, sem correção: decidir as camadas |

Uma área cheia de verde ↓ sob um anticiclone é o sinal clássico de uma abertura dura; vermelho ↑ setas ao longo da rota dizem que as camadas estão quebrando, embora a cor da célula ainda é boa.

A caixa Correções Meteorológicas desliga essas correções para ver o modelo de 1.2.

Validação (ponto 14): nas 593 ligações a 144 MHz entre 29 de dezembro de 2021 e 2 de janeiro de 2022, em comparação com as mesmas rotas e duas semanas depois, o índice de separação (0,5 = nenhuma, 1 = perfeita) é 0,79 sem correções e 0,91 com correções (antes do teto a 16 dB). A mesma comparação mostra o limite principal: o conduto no mar em baixa altitude, que naqueles dias trazia os sinais entre Campânia e Ligúria, não é visível nos níveis do GFS.

## 9 ter. Notícias 1.3.2: duas estimativas, teto, alta pressão, mar, estações, cumes

estimativa prudente e agressiva. O ganho do gradiente aumenta de 0 dB até o limite de normal até 10 dB até o limiar de super-refração. Na camada 1000–850, o limiar prudente é Bean e Dutton (100 N/km); o limiar agressivo é o limiar clássico de super-refracção de 79 N/km (k 2; P.453 usa −100 N/km nos primeiros 100 m), que com k50 = 157/(157 – ΔN) é 2 (k = 2,5 corresponde a cerca de 94 N/km). O cálculo ponto-ponto mostra as duas perdas ladeadas, com um conduíte que aprisiona a banda coincide. O mapa tem cuidado.

Só são pesquisadas estradas e dutos até 2500 m acima do solo: quanto mais altas as antenas de rádios amadores não as exploram. Com 1500 m a validação perdeu um ponto de separação e 4% das conexões acima de 16 dB, pois no inverno as reversão de subsidência são muitas vezes entre 1500 e 2500 m.

Alta pressão estendida. +1 dB em que pelo menos 7 das 9 células em redor têm uma pressão reduzida para o mar igual ou superior a 1020 hPa e o vento é fraco nas camadas baixas (10 m abaixo de 5 m/s, 850 hPa abaixo de 8 m/s), excepto para movimentos ascendentes.

Peso do mar. No cálculo ponto-ponto o ganho das camadas é multiplicado por 0,8 + 0,4·μ1, onde μ1 é o fator de ITU-R P.452 (eq. 51) no longo trecho contínuo de terra: 1 em mar aberto, pequeno com longos trechos de terra.

Postos e conduzidos. Quando um conduíte que aprisiona a banda só cobre parte do trato, a parte de cada antena é comparada com a base e a parte superior do conduíte no início e no final da seção coberta; o ganho é multiplicado por 0,5 + 0,5·?(−ΔhTX/300)·e^(−ΔhRX/300)), com Δh a distância em metros fora do ducto. Com o conduíte em quase toda a rota é o acoplamento do § 10.

Camada e cumes. Se o topo da camada limite do GFS (taxa de solo da maior parte do modelo de altura da camada limite) exceder as cristas da rota (máximo local mais de 300 m, se o mais alto exceder 500 m), a camada passa sobre as montanhas sem quebrar: +1,5 dB para a fração de cumes cobertos. É a observação de IT9GSF nas aberturas da Sicília à Alemanha com Tyrrhenian favorável.

Níveis próximos ao solo no mar. Com a fonte NOMADS o programa também baixa a temperatura da superfície (no mar é o SST), temperatura e umidade a 80 m e na camada 30-0 hPa sobre o solo. Nos pontos de mar (taxa-modelo inferior a 5 m) estes níveis são adicionados ao perfil, sob o primeiro nível de pressão, para ver o ducto entre 100 e 200 m que os níveis de pressão não resolvem. Na terra não se usa: as camadas da noite e do dia ainda não são válidas. Open-Meteo só dá a temperatura da superfície.

Oleoduto de evaporação. Do SST, da temperatura e umidade para 2 m é estimada a altura δ do tubo de evaporação com o perfil logarítmico neutro (como no modelo de Paulus e Jeske, sem a correção da estabilidade): o ar para o cabelo da água está saturado para o SST (98% para o sal), portanto,

```math
\delta = \frac{N_{mare} - N_{2m}}{0,157\,\ln(2/z_0)}, \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

limitado entre 0 e 40 m. Para capturar 144 MHz, seria necessário cerca de 180 m (Kerr), em seguida, a 144 MHz o ducto de evaporação reforça pouco; de 432 MHz para cima, com antenas baixas no mar, muito (ponto 11 bis). Digite a equação parabólica e na linha Correções 1.3.2.

Hora do dia (visita). O programa calcula a altura do sol em cada ponto. De dia a dia na terra, com o sol sobre 15° e camada limite sobre 800 m ou vento sobre 5 m/s, adverte que os dutos de terra são remodelados; à noite, com sol abaixo de −3°, vento abaixo de 3 m/s e camada limite abaixo de 300 m, adverte que com céu sereno são possíveis conduzidos pela irradiação, que cai após o nascer do sol. Não no mar. Por enquanto são vistos, não números: A validação de dezembro não tem dias de verão suficientes para calibrá-los. São dois pontos que o autor considera importantes, a partir da observação diária.

Perfil normal CRPL (alternativo). Em vez de 40 N/km fixo a diminuição normal segue a atmosfera de referência exponencial CRPL: N(h) = Ns·e^(−c·h), com −ΔN no primeiro km = 7,32·e^(0,005577·Ns) (Bean e Thayer 1959). Com ar molhado (Ns alto) o normal é mais íngreme e serve um gradiente mais forte para dar ganho; na altitude é mais doce. Acaba mal até que a validação diga que ajuda.

## 9 quater. Contraste ar-mar e mares baixos: o Adriático (de 1.3.3)

As ondas de rádio não sentem o fundo do mar: sentem o contraste entre o ar e a superfície da água. A profundidade conta porque decide quão rapidamente a temperatura do mar segue a do ar.

O Adriático é um mar baixo. A profundidade média é de cerca de 250 m, mas a bacia do norte raramente excede 100 m e o Golfo de Trieste permanece abaixo de 25 m; apenas para o sul desce mais de 1200 m. Uma camada de água tão fina aquece e esfria em poucos dias, o tirreno em semanas. Existem três situações típicas:

1. Primavera e início do verão, favorável. O mar ainda é frio, mesmo para a água doce dos rios Alpino e Po; chega ar quente e seco da planície ou dos Balcãs. Ar quente acima da água fria forma uma inversão no mar (oleoduto de advecção): é a condição clássica das aberturas entre Itália, Eslovénia e Croácia.
2. Outono e inverno com bora, desfavorável. Ar frio acima de um mar mais quente: a camada baixa torna-se instável, mistura e o conduíte quebra.
3. Depois de uma bora, oportunidade. Só porque o mar é baixo, uma bora arrefece alguns graus em poucos dias. Se você entrar em um anticiclone com ar quente, o contraste ar-mar é forte e o conduíte é mais robusto do que o habitual.

O Adriático é também um canal fechado entre Apeninos e Dinastia, com menos de 200 km de largura: a camada do mar permanece confinada, e as rotas ao longo do eixo (Apúlia-Veneza-Trieste, cerca de 700 km) permanecem todas no mar, a melhor condição para um longo conduíte.

O que o programa calcula. Nos pontos de mar, com as correções meteorológicas e a caixa «Contrasto aria-mare»:

| Condição | Correcção |
| --- | --- |
| temperatura potencial a 925 hPa (ou 950) sobre o SST de 4 K |  |
| para além do SST de 7 K | +2 dB |
| com humidade do ar a 925 hPa (mais de 80%) | −0,5 dB nestes bónus |
| mar refrigerado de 1,5 °C ou mais em 72 horas antes, com contraste favorável |  |
| mar de ar quente a 2 m de 2 °C (mistura) | −1,5 dB |
| mar quente de 4 °C | −3 dB |

A correção total permanece entre −3 e +3 dB e, sem conduíte, o ganho permanece sob o teto amarelo. Os limiares são temporários: na atmosfera padrão a temperatura potencial para 925 hPa excede a do mar de cerca de 2-3 K, então 4 K já indica um inverso.

A memória da SST. Os modelos mantêm a temperatura do mar quase estável durante a previsão. A diminuição recente é derivada da análise dos três dias anteriores (Open-Meteo, apenas temperatura de superfície, apenas células marinhas): máximo de 72 horas antes menos o valor atual. Se o serviço não responder, o bônus de memória não se aplica.

Limites. O SST dos modelos abaixo da costa e no Adriático superior é grosso; a caneta fria do Po, por exemplo, é mal resolvida. A Batimetria não entra no cálculo: as fontes dão sempre o SST, que já resume o efeito do fundo do mar. O contraste ar-mar sobrepõe-se em parte no final da estabilidade de Misme (§ 9 bis); por esta razão, os bónus são pequenos. Os limiares serão o tarato com os corredores dos comerciais e o QSO através do Adriático.

## Nove quinquies. Tempo profundo: ar frio no solo, mar quente e gancho para as camadas em altitude (a partir de 1.6.0)

O GFS tem células de cerca de 25 km e poucos níveis perto do solo: não vê o ar frio que é formado em uma noite serena e calma em torno da estação, nem a verdadeira diferença entre ar e mar ao longo da costa. Com a caixa "Metodo em profundidade (ICO/AROME, METAR)", o cálculo da rota pede algo mais.

Dados. Nos dois extremos e em 2–4 pontos intermédios (de acordo com o comprimento) o programa pede ao Open-Meteo os padrões de malha fina, do extremo mais largo ao mais largo: AROME HD di Météo-France (1,3 km, França e Córsega), ICON-2I di ItaliaMeteo-ARPAE (2,2 km, Itália), ICON-EU del DWD (7 km, Europa). Leva a temperatura a 2, 80, 120 e 180 m, orvalho, vento a 10 m, temperatura da superfície (no mar é SST) e pressão. O aeroporto mais próximo é METAR (aviationweather.gov, NOAA), se estiver dentro de 40 km e com menos de 200 m de diferença de altitude: temperatura e orvalho observados, na parte da estação (−6,5 K/km e −2 K/km), substituir o modelo a 2 m. Os dados são mantidos por 30 minutos; em casos históricos não pedem.

Ar frio ao solo, aos extremos. Com a umidade específica dos 2 m mantida constante (hipótese prudente), o programa calcula o gradiente de refração entre 2 m e o nível mais elevado disponível (180, 120 ou 80 m) e, se M cair, o déficit e o comprimento de onda máximo preso (Kerr).

| Condição extrema (antena dentro da camada) | Correcção |
| --- | --- |
| inversão (ar quente pelo menos 1 K) com canal de terra que prende a banda | +3 |
| inversão com superrrefracção (dN/dh ≤ −79 N/km) |  |
| antena sobre o reverso, ou nenhum reverso |  0  |

O total dos dois extremos é no máximo +4 dB. A 144 MHz, uma inversão de 100-200 m raramente prende a banda (ele precisaria de um forte déficit): geralmente, ela fortalece apenas a refração. Valores provisórios, a calibrar com manchas.

O mar mais quente no ar. No inverno, em uma costa como a costa tirrênica, o mar (16-17 °C) é muitas vezes mais quente do que o ar (10-12 °C). O ar frio acima da água quente aquece do fundo, torna-se instável e mistura: no trato marinho os dutos desaparecem para o chão e os de evaporação. Uma camada a altitude (por exemplo, uma inversão de subsidência em 950–925 hPa) permanece. Por esta razão, a partir de 1.6.0, a penalidade ar-mar de § 9 quater (−1.5 e −3 dB) é válida apenas para as camadas próximas ao solo; para uma camada com a base mais de 150 m do solo nada é removido, tanto no mapa como no cálculo da rota. No cálculo da rota, o resíduo ar-mar vem dos modelos finos, e o resultado diz claramente: "o mar mais quente do ar de 6 °C: no trato marinho o ar é agitado, sem leva ao solo ou evaporação; conta apenas a camada em altitude".

Anexo-me a uma camada em altura (ângulo crítico). Uma camada elevada só traz o sinal que pode entrar. Um raio de partido horizontal de uma antena atinge Δ metros mais alto com um ângulo de cerca de Ł(2Δ/ae), com ae □ 8500 km; o ducto o detém se o ângulo não exceder o ângulo crítico. O descolamento máximo entre antena e camada:

Δmax = ae · défice · 10 a 6 □ 8,5 m para cada unidade de défice M

Com um déficit de 20 M o sinal entra se a antena estiver a cerca de 170 m da base da camada. O cálculo utiliza Δmax em dois pontos: no conduíte em toda a seção (§ 10) o acoplamento só conta o descolamento para além de Δmax (3 dB + 1 dB cada 10 m mais); no conduíte parcial o fator nas estações é 0,3 + 0,7·√(fT·fR), com f = e^(−(distacco − Δmax)/200 m). Se nenhuma das duas antenas chegar à camada, o resultado indica-a: acoplamento fraco, abertura improvável, a menos que a camada desça em direção à costa ou com uma antena em altitude (ver "estrada da montanha", § 10 bis).

A linha "método local" do resultado mostra os modelos utilizados, o METAR, a reversão para os dois extremos, o descarte ar-mar e o gancho. A caixa pode ser desligada para retornar ao cálculo de 1.5.

## 9 sexies. Probabilidade de inundação por rádio (a partir de 1.7.0)

O GFS tem poucos níveis próximos do solo (2 m, em seguida, 1000, 975, 950, 925 hPa): um conduíte de 30-100 m muitas vezes cai entre dois níveis e o perfil não resolve. Comparado a um ano de onda de rádio com o arquivo GFS, foi visto que o gradiente de refração GFS entre o solo e 100 m sozinho reconhece os gasodutos apenas melhor do que o caso (AUC 0.58). Muito melhor eles fazem outros tamanhos que o GFS dá bom.

Dados de formação. 13 297 ondas de rádio (00 e 12 UTC) de 22 estações do Mediterrâneo (IGRA v2 arquivo da NOAA, dezembro de 2021 – novembro de 2022): Prática do mar, Trapani, Decimomannu, Grottaglie, Udine, San Pietro Capofiume, Cuneo, Ajaccio, Nîmes, Madrid, Murcia, Palma de Maiorca, Zadar, Atenas, Salónica, Heraklion, Chipre, Smyrna, Isparta, Argel, Tunis, Marsa Matruh. Para cada pesquisa, busca-se um conduíte nos primeiros 500 m (dN/dh ≤ –157 N/km entre dois níveis): há em 34% dos casos, no solo (base abaixo de 50 m) em 23%, elevado em 11%. O GFS do mesmo ponto e do mesmo tempo vem do Open-Meteo, com as mesmas variáveis que o programa baixa.

Variável. O modelo olha: os gradientes de N em 0–100, 100–300 e 300–500 m (quota calculada a partir do solo como no resto do programa); temperatura e humidade a 2 m; vento a 10 m; diferença entre o ar a 2 m e a superfície (no mar o SST); inverter e saltar de humidade entre 2 m e o primeiro nível acima do solo entre 975, 950 e 925 hPa, e a altitude desse nível; Os mais úteis são o salto de umidade, a temperatura a 2 m, o ar mais quente ou mais frio da superfície e o inverso.

Modelo. Um conjunto de 200 árvores de decisão rasas (aumento gradual) para cada um dos três casos: conduzido qualquer, no chão, elevado. Árvores são escritas no programa como tabelas (sem biblioteca externa, ele também funciona no Windows 7). Verificar metade dos meses deixados de fora da formação:

| Método | AUC | CSI Best |
| --- | --- | --- |
| Apenas gradiente GFS 0–100 m (como antes) |  0,58  |  0,34  |
| modelo de onda de rádio, conduzido qualquer |  0,78  |  0,45  |
| modelo, apenas condutas de terra |  0,73  |  —  |
| modelo, apenas dutos elevados |  0,83  |  —  |

Deixando de fora uma estação inteira em um momento (caso de um lugar sem radiosons) a AUC permanece entre 0,68 e 0,89 quase em toda parte: ilhas e costas 0,68–0,75 (Ajaccio, Chipre, Heraklion, Palma), Itália e Adriático 0,79–0,85. Não funciona no interior da Anatólia (Smirne, Isparta, 0.5): fora do clima costeiro mediterrânico o valor deve ser tomado com cuidado. Um modelo treinado em ERA5 em vez de ondas de rádio foi pior (AUC 0,67) e não é usado.

Utilização no cálculo. A probabilidade é calculada em cada ponto da grade e ao longo da rota. A linha "Probabilidade de Conduto" do resultado mostra a média ao longo da rota, no solo e acima, e a frequência climatológica (34%).

Com a «Probabilidade de conduíte em ganho (tentar)» em Detalhes, a probabilidade também entra no ganho, apenas quando o perfil GFS já não tem um ducto completo ou macio, que prende a banda:

| Probabilidade | Correcção |
| --- | --- |
| acima de 34% | de 0 a +4 dB (100% → +4 dB) |
| abaixo de 34% | de 0 a −2 dB (0% → −2 dB) |

Sem conduíte resolvido o ganho permanece, no entanto, sob o teto de amarelo (16 dB).

Porque a caixa está desligada. Nas decodificações FT8 de abril de 2022 (§ 14) nem a probabilidade, nem a correção, separam os dias de abertura dos dias de comparação. A probabilidade média ao longo das vias recebidas foi menor nos dias de abertura do que duas semanas depois: AUC 0,38 para qualquer ducto, 0,36 para o acima. Além do ganho, a separação é reduzida de 0,53 para 0,50–0,52 em todas as variantes testadas (+4/−2 dB, +6/−3 dB, apenas extra, apenas elevada). O modelo reconhece os dutos medidos por radiosons, quase sempre baixos e muitas vezes acima do solo, não abrindo a 144 MHz em centenas de quilômetros de mar. O teste sobre o caso no final de dezembro de 2021 ainda está por ser feito. Até lá, os dados são apenas uma informação.

O estudo e roteiro que gera árvores estão em ferramentas/redes (estudo. py).

## 10. Realizado em toda a rota

Se a camada aprisionar a banda em pelo menos 80% da fracção utilizada e as estações não estiverem à vista, calcula-se também a perda na conduta: espaço livre, mais acoplamento das antenas (3 dB se estiverem dentro da conduta, mais se estiverem acima ou abaixo), mais atenuação residual γd = 5·10−5·ae·f^(1/3) dB/mrad do IQTU-R P452. Se for inferior à perda sem trope torna-se a perda esperada. [6]

Uma banda permanece no conduíte somente se seu comprimento de onda não exceder λmax = 2√2·(2/3)·√(ΔM·10−6)·d (Kerr, eq. 17 [11]). Para esta mesma camada pode prender os 23 cm e 70 cm, mas não os 2 m. No entanto, o limite não é líquido: Kerr adverte que mesmo as ondas várias vezes mais sofrem muito do conduíte, e Hepburn e o Livro DX VHF/UHF falam de bordas "esféricas" e dutos "perdidos". A partir de 1.3.1 o programa utiliza uma conduta suave: se λmax estiver entre λmax e 3·λmax, o ganho passa gradualmente de 15 dB (λ = 3·λmax) para o ganho total da conduta (λ = λmax), com o s = (λmax/λ − 1/3)/(2/3). Nesse caso, as cores do canal são permitidas. O log e a linha Meteo ao longo da rota indicam os pontos com ducto macio.

## 10 bis. Via Monte

Quando o correspondente é fechado atrás do horizonte, o programa busca a melhor direção para apontar as antenas: a inclinação iluminada espalha o sinal como alvo de radar. Ele percorre o horizonte a cada 5o (exceto ±15° em torno do correspondente) e em cada direção leva o ponto de horizonte iluminado, mais de 100 m e entre 1 e 60 km. Uma estimativa rápida (espaço livre, conversão bitáctica e 10 dB para cada nível de horizonte do difusor para o correspondente) escolhe os 4 mais promissores, pelo menos 15° entre si; para cada:

- tratar 1, estação → alívio, no espaço livre;
- trata 2, relevo → correspondente, calculado como se o relevo transmitido de 10 m acima do topo, com a mesma previsão (sem equação parabólica);
- conversão com equação de radar bistático, com σ = σ0·A, σ0 = −15 dB (montanha em VHF/UHF) e A a área iluminada pelo feixe R1 (até 20 km2):

```math
L_{via} = L_{fs}(R_1) + L_2 + 10\log_{10}\frac{\lambda^2}{4\pi\,\sigma_0 A}
```

A linha "Ponto Recomendado" indica o azimute da melhor rota, se custar menos que o direto. Em 144 MHz, com um alívio de 20 km e um yagi de 15°, a estrada de montanha custa cerca de 45 dB mais do que a 2 rota sozinha: só acontece quando o direto é fechado por obstáculos vizinhos. A estimativa é bruta (±10 dB), especialmente para σ0.


Sem perda para a montanha (opção, de 1.3.2). Com o "Via monte sem perda até a montanha" a queda entre a estação e o ponto de difração é considerada nula: é como carregar a estação no topo ( antena a 10 m acima do ponto, mesma potência, antena e cabo). A rodada do horizonte então escolhe o ponto com o horizonte mais livre para o correspondente (em paridade, o mais alto) e o resultado mostra a rota do ponto para o correspondente, com sinal e S/N, próximo ao total com a difusão. É um limite otimista: diz se a direção abre quando a montanha levanta bem o sinal, ou onde ir no laptop. Cada ponto é dado com o dez caracteres.

## 10 ter. Entrada para uma conduta distante

Se o conduíte que aprisiona a banda começa longe, além do horizonte da estação, o sinal deve chegar. O programa traz o sinal para o ponto de partida, no meio do conduíte, para difração: ao longo do perfil de Copérnico GLO-30 procura a borda com o parâmetro Fresnel mais alto (ITU-R P.526), com o inchaço da terra equivalente,

```math
\nu = h\,\sqrt{\frac{2}{\lambda}\left(\frac{1}{d_1} + \frac{1}{d_2}\right)}, \qquad J(\nu) = 6,9 + 20\log_{10}\left(\sqrt{(\nu - 0,1)^2 + 1} + \nu - 0,1\right)
```

mais atenuação devido à curvatura do topo (obstáculo redondo, P.526-16 § 4.2), com o raio R estimado do solo de Copérnico GLO-30 até ±1 km da borda,

```math
T(m, n) = 7,2\,m^{1/2} - (2 - 12,5\,n)\,m + 3,6\,m^{3/2} - 0,8\,m^2, \qquad m = R\,\frac{d_1 + d_2}{d_1 d_2}\left(\frac{\pi R}{\lambda}\right)^{-1/3}, \qquad n = h\,\frac{(\pi R/\lambda)^{2/3}}{R}
```

(para mn > 4 é o formulário 34b da recomendação). Barsis (NBS, 1963) medido em três longas rotas sobre uma montanha (Colorado, Alasca, Europa) perdas médias de 10-20 dB acima da borda ideal de Fresnel-Kirchhoff: o arredondamento explica muito (Barsis e Kirby, 1961: Pikes Peak com um raio de cerca de 11,5 km). O resultado se compara com difração em solo esférico liso; é o pior. Em seguida, o sinal viaja na conduta: espaço livre em toda a rota, atenuação residual de P.452 na seção na conduta e acoplamento do correspondente (3 dB dentro, 1 dB a cada 10 m fora). Se esta perda for inferior à perda esperada, torna-se o mecanismo ("conduta (entrada por difração)"). É a premissa do autor sobre a geografia italiana: com um obstáculo próximo bem abaixo da linha, v é negativo e a entrada custa pouco; com uma frente dorsal custa 15-30 dB.

## 10 quater. ITM (Longley-Rice) e saída da conduta

A partir de 1.3.2 o programa contém o Modelo de Terraim Irregular 1.2.2 do NTIA/ITS (Longley and Rice, ESSA ERL 79-ITS 67, 1968; Hufford, Longley and Kissick, NTIA 82-100, 1982), traduzido para C# pelo código oficial do governo dos EUA, que está livre de direitos. A tradução dá os mesmos números que o original: compilação automática compara-o cada vez com o código NTIA C++ em cinco casos de teste (baixo abaixo de 0,01 dB).

O ITM calcula a perda em atmosfera normal no perfil real Copérnico GLO-30: visto com a reflexão do solo, difração (espigol e terra esférica pesando sobre a rugosidade do solo Δh, ou seja, a diferença entre o percentil 10 e 90° das cotas em torno da reta dos quadrados mínimos) e troposcatter. A reatividade do solo é reduzida para a porção média da rota, $N_s = N_0\,e^{-h/9460}$, e dá a curvatura da terra equivalente,

```math
\gamma_e = 157\cdot10^{-9}\left(1 - 0,04665\,e^{N_s/179,3}
ight)\ \mathrm{m}^{-1}
```

O programa utiliza o clima de rádio da rota escolhida como no § 10 sexies (até 1.3.4 sempre o mar temperado, com N0 320 na terra e 350 no mar), com N0 a partir da reatividade média do lugar (solo εr 15, σ 0,005 S/m; mar εr 81, σ 5 S/m), polarização horizontal e variabilidade ao longo do tempo sem esse lugar (o perfil é conhecido). Mostra a perda excedida em 50% do tempo e a que você tem em 10% e 1% do melhor tempo. O ITM não modela os dutos: sua variabilidade ao longo do tempo é estatística, pelo clima. Ele serve como um segundo cálculo da linha de base ao lado de P.452; a diferença entre os dois dá uma ideia de incerteza.

O segundo uso é o trecho final após um conduíte que termina antes do correspondente. No ponto de saída, uma antena virtual é colocada a meio caminho do conduto e o ITM calcula o trato para o correspondente, como excesso sobre o espaço livre a 50% do tempo. Perda total é

```math
L_{uscita} = L_{fs}(d) + A_{TX} + \gamma_d\,\theta_{condotto} + A_{ITM}(d_{uscita} \to RX)
```

em que um TX é o acoplamento da antena (3 dB dentro, 1 dB a cada 10 m fora) se a conduta começar perto, caso contrário a difração de entrada de § 10 ter. É o limite que o autor se deu: continuidade da camada mais, no máximo, atenuação residual. Se for inferior à perda esperada, torna-se o mecanismo ("conduta (saída e estiramento final ITM)").

## 10 quinquies. Aprofundamento: ilhas, estreitos e descontinuidade terra-mar

Um exemplo do Golfo de Nápoles (Anacapri, JN70CN) para o Mediterrâneo ocidental mostra onde as rotas cruzam as ilhas:

| Destino | Azimut | Onde atravessa as ilhas | Obstáculo |
| --- | --- | --- | --- |
| Barcelona |  279°  | Norte da Sardenha (Gallura) até 41,05° N, entre 420 e 490 km | cerca de 30 km ao sul da Bocche di Bonifacio; a Limbara (1359 m) a cerca de 20 km da linha |
| Bocche di Bonifacio |  282°  | o estreito até 41,3° N | cerca de 11 km |
| Marselha |  296°  | Córsega Central a 42,2° N | montanhas até 2700 m: uma conduta abaixo de 2 km pára |
| Valência, Baleares |  260–265°  | Sardenha Central | alívios internos |

Para Barcelona é suficiente apontar para 282° em vez de 279° porque o eixo passa das bocas: 3o, dentro do feixe de um yagi normal.

A boca é um estreito? Para os dutos baixos, abaixo de algumas centenas de metros, sim: as ilhas são muradas, e acima da terra, de dia, o aquecimento quebra a inversão. O estreito em si é suficientemente largo: cerca de 11 km, contra uma primeira zona de Fresnel a menos de um quilómetro a metade de uma rota de 1000 km em 144 MHz. O problema é o tempo. As Bocas são um funil para o vento: magra e mistral aceleram e removem a camada baixa. Muitas vezes a passagem é aberta como geometria, mas perturbada como atmosfera. Com um anticiclone estável e pouco vento pode em vez disso ser a boa passagem.

Disparidade terra-mar. Eles contam. Um conduíte formado na costa tirrênica é interrompido: o sinal sai do conduíte (a seção após a saída, § 10 quater) e deve retornar a outro conduíte no mar dos Baleares, pagando novamente o acoplamento. Os conduítes em altitude, acima de 1500 m, passam sobre a Gallura sem perceber; para Córsega central não se aplica.

Na prática: se a rota cruza uma ilha montanhosa, tentar algum grau de correção para o trecho de mar livre, mas não contar com a passagem com vento forte no estreito.

## 10 sexies. Clima de rádio TN101 e variabilidade temporal (a partir de 1.3.5)

O TN101 § 10 [25] descreve como a perda de uma rota além do horizonte varia ao longo do longo período em torno da mediana, com diferentes curvas por clima: a função Y(q) diz quantos dB a perda cai no q% do melhor tempo. O ITM contém essas curvas para sete climas. O clima conta muito: no mar no clima marinho temperado, a 144 MHz, em 10% do tempo você ganha muito mais dB do que na terra no clima continental, porque os dutos são mais frequentes.

O programa já não corrige o clima: escolhe-o para cada ponto médio, por isso funciona em todo o mundo e não apenas na Europa. Baixar do Open-Meteo [26] três anos de valores diários da reanálise ERA5 (temperatura, umidade e pressão do solo, chuva) para a célula de 0,5° do ponto médio, uma vez apenas; os valores permanecem em Data/CLIMA. Restauração do solo

```math
N_s = \frac{77{,}6}{T}\left(P + 4810\,\frac{e}{T}\right)
```

dia a dia, então a média anual e excursão entre médias mensais, umidade média e chuva anual. As regras seguem as descrições dos climas do TN101 § 10.2; os limites entre um clima e o outro são um critério do autor:

- mais de 60° de latitude: temperado continental (o TN101 não tem curvas para o clima polar);
- menos de 250 mm de chuva por ano e humidade média inferior a 50%: deserto (Ns típicos 280);
- A 20° do equador, Ns de, pelo menos, 350 e excursão até 30: equatorial (Ns típicos 360);
- até 32° e uma excursão de, pelo menos, 60: subtropical continental, ou seja, monções (excursão típica 60–100);
- Entre 10° e 32° com Ns de, pelo menos, 340: marinho subtropical (Ns típicos de 370);
- ambos os horizontes no mar, mais de 20°: mar temperado no mar (é a definição do TN101);
- excursão até 30 perto do mar (mar na rota ou umidade média de pelo menos 75%): mar temperado na terra;
- Continentais temperados (excursão típica 20–40).

N0 para ITM é a média reduzida ao nível do mar, N0 = Ns·e^(h/9460). Sem uma rede, uma regra de reserva é usada apenas com a latitude e a fração do mar, e a linha diz isso.

Testes com dados ERA5 2023-2025: Capri Ns 339 com excursão 45 (temperatura continental na terra, temperada no mar quando ambos os horizontes estão no mar); Londres 327 e 16 (estrela temperada); Viena 319 e 24 Abidjan 381 e 11 (equatorial); Miami 365 e 36 (marido subtropical); Delhi 337 e 82 (conconcontinental subtropical); Riad 278 e 37, 90 mm (deserto). No Chile: Antofagasta 341 e 19 (semeia subtropical: a costa de Atacama, com o reverso quase fixo baixo do Pacífico), Calama 232 no chão, 2257 m, 14 mm de chuva (deserto), Valparaíso 331 e 11 (seam temperado), Punta Arenas 313 e 5 (semeada temperado).

A linha "Clima de rádio ( TN101)" mostra o clima, a razão, Ns com metade da excursão e Y: quantos dBs ganham em 10% e 1% do tempo e quantos perdem em 90%. Trata-se de estatísticas de longo prazo e permanece separado da previsão: a perda esperada segue o tempo de hoje com os perfis GFS, e somar as duas coisas contariam o dobro da mesma propagação anormal.

## 10 septies. Confiabilidade da previsão e verificação com radiossons (a partir de 1.4)

Verificação de radiosons. O GFS vê os dutos menos bem do que parece: sua resolução vertical perto do solo é de cerca de dez metros, e a camada de um reverso é muitas vezes mais fina. Para saber quanto confiar no modelo aqui e hoje, o programa compara-o com as ondas de rádio reais da estação mais próxima, a partir do arquivo IGRA v2 do NOAA [27] (domínio público):

- tira da lista de estações o ativo mais próximo dentro de 600 km (para Capri, Practice of Mare, ITM00016245);
- baixar o arquivo do ano atual (ele atualiza a cada poucos dias) e mantém os lançamentos de 00 e 12 UTC últimos 15 dias;
- para cada lançamento deriva a reatividade N nível por nível (com a umidade ou depressão do ponto de orvalho), as cotas dos níveis que não os têm com a equação ipsométrica a partir da altitude da estação, o gradiente do primeiro km e o conduto mais forte abaixo dos 3000 m (M que cai com a cota de pelo menos 2 unidades);
- baixar do serviço de previsões históricas do Open-Meteo [15] os perfis GFS do mesmo ponto nas mesmas horas e analisá-los com o mesmo código de previsão;
- conta os ductos observados que o GFS viu, os que faltam e os falsos alarmes, e o descarte médio e quadrado do gradiente.

A verificação vai em segundo plano para o primeiro cálculo de um tratamento, no máximo a cada 12 horas; os arquivos permanecem em Data/IGRA e os números no registro de cálculo. As mensagens radiosonda provenientes da rede meteorológica mundial (TEMP) têm apenas os níveis padrão e significativo: os dutos muito finos escapam também para eles, e a comparação diz acima de tudo se o GFS é muito errado de uma forma ou de outra.

Confiabilidade. A linha "Afidabilidade" dá um julgamento alto, médio ou baixo sobre o ganho esperado. Não é uma probabilidade calibrada, que exigiria anos de comparação com links reais (§ 14), mas uma soma de pontos sobre como pistas independentes (código do autor):

| Endereço | Pontos |
|---|---|
| Concordância entre os modelos: desvio médio entre a perda esperada e P.452 com os ductos, equação parabólica e entre a linha de base e a MTI | até 3 dB +1; mais de 8 dB -1 |
| Previsão antecipada | dentro de 24 horas +1; mais de 72 horas −1 |
| Continuidade da camada fundadora do tratamento | pelo menos 70% +1; abaixo de 30% -1 |
| Persistência da camada nas horas vizinhas | pelo menos 70% +1 |
| Verificação por radiossonda | GFS apenas pelo menos 3 vezes em 4 +1; menos de um em cada dois −1; gradiente errado de mais de 15 N/km −1 (máximo −1 ao todo) |
| Confirmação ao vivo ao longo da rota (cluster, PSKReporter, APRS, FM-DX), apenas para o tempo atual | 1–2 pares de estações +1; 3 ou mais +2; aberturas com um ganho esperado abaixo de 2 dB −1 |

Alta de 3 pontos, média de 0 a 2, baixa abaixo de zero. Uma confirmação ao vivo conta como um par de estações diferentes, na direção dentro de 20° da rota e com o ponto médio dentro de 150 km da sua linha, na última hora e meia. No caso dos arquivos (§ 3 ter), não há radiosons ou confirmações ao vivo.

## 11. Comparação com ITU-R P.452

A linha de comparação P.452 aplica o método ITU para dutos e reflexão sobre camadas (P.452 § 4.5 [6]) com a mediana ΔN do GFS em vez do climatológico e p = 20% como constante de calibração, como no estudo CSIRO [10]. Inclui a perda do acoplamento empírico Alf abaixo de 0,5 GHz (cerca de 28 dB a 144 MHz, 3,5 Trata-se apenas de uma comparação: a perda esperada continua a ser a do ponto 9.

De 1.4: P.452-18 completo e verificado. A comparação agora usa todo o método básico do P.452-18 [29] (§ 4.1–4.6): espaço livre com gás e multicaminho, difração com a terra esférica e o perfil de Bullington na superfície lisa correta para obstáculos, troposcatter, dutos e reflexão sobre camadas, e sua combinação. O ΔN e o N0 vêm do GFS e do lugar em vez dos mapas da ITU. O código foi verificado com os casos de teste oficiais do grupo de estudo 3 da ITU (coletado no projeto Py452 [29]): nos 194 casos até 2 GHz sem engolir o solo o desvio médio na perda total é de 0,06 dB, o máximo de 0,54 dB; difração 0,10 dB em média, troposcatter 0,002 dB. A verificação corrigiu dois erros das versões anteriores: o termo de acoplamento dos dutos usou a frequência em MHz em vez de em GHz (cerca de 60 dB de excesso, offset em outro lugar), e a difração partiu de quotas da superfície lisa já limitada, com erros até 15 dB em certos perfis.

O ITM (§ 10 quater) também foi comparado com os casos de teste do código NTIA [30] (ponto): as cinco secções do ficheiro oficial dão os mesmos valores por cento de dB.

## 11 bis. Equação parabólica (de 1.3.1)

A Linha de Equação Parabólica é um quarto cálculo, apenas de comparação, feito como programas profissionais para os ductos (PETOOL; o framework de propagação de onda de M. Lytaev, licença MIT): em vez de estimar o ganho das camadas, a onda avança ao longo da rota com o método split-step de Fourier dentro do perfil refrativo M modificado do GFS, retirado do ponto de previsão mais próximo de cada distância. Os níveis de GFS são adicionados aos saltos estimados dos ductos potenciais (cálculo A, 50 m na meia camada). O solo Copérnico GLO-30 entra em etapas (sob o solo o campo é nulo), o solo é condutor e o feixe da antena é um gaussiano com a abertura estimada a partir do ganho. O cálculo vê os conduítes, os que perdem, a difração e o acoplamento das antenas; não vê o troposcatter, que é adicionado separadamente. Em seguida, o 'perfil match': o mesmo com atmosfera padrão menos aquele com o perfil esperado.

A partir de 1.3.2:

- O propagador está em ângulo largo, com a fase exacta do espaço livre:

```math
\hat{u}(x + \Delta x, p) = \hat{u}(x, p)\, e^{\, i \Delta x \left( \sqrt{k^2 - p^2} - k \right)}
```

- o fundo no mar e na planície costeira a altitude zero reflecte com o coeficiente de Fresnel na polarização horizontal, εc = εr − j·60·λ·σ (mar εr = 81 e σ = 5 S/m; país 13 e 0,006 S/m), no ângulo claro da rota:

```math
\Gamma_h = \frac{\sin\psi - \sqrt{\varepsilon_c - \cos^2\psi}}{\sin\psi + \sqrt{\varepsilon_c - \cos^2\psi}}
```

- a rugosidade do mar reduz a reflexão consistente de acordo com Miller e Brown, com a altura efetiva das ondas do vento para 10 m (σh = 0,0051·U2):

```math
\rho = \exp\left[-2\left(k\,\sigma_h \sin\psi\right)^2\right]
```

- no mar, o perfil M inclui a conduta de evaporação (ponto 9 ter) com o perfil logarítmico neutro:

```math
M(z) = M_s + 0,125\left[(z - z_s) - \delta\,\ln\frac{z + z_0}{z_s + z_0}\right], \qquad z_0 = 1,5\times10^{-4}\ \mathrm{m}
```

Ele testa com o protótipo (10 m de antena no mar, ganho na atmosfera padrão de 100-300 km): com δ = 10-30 m o ducto de evaporação dá 1-3 dB a 144 MHz, 8-37 dB a 432 MHz e 21-66 dB a 1296 MHz. Em 144 MHz em polarização horizontal, o mar reflete quase como um metal, e a rugosidade conta pouco: o novo fundo muda alguns décimos de dB; conta mais de 432 MHz para cima.

Limites: acima da terra o perfil vertical permanece o dos níveis de GFS, de modo que os dutos finos permanecem invisíveis; o solo em etapas é aproximado; o feixe permanece dentro do 6o.

## 12. antenas, sinal e ruído

- Yagi DL6WU: 9,4 + 7,8·log10(boom/λ) dBd (2,35 dB para duplo boom, DL6WU medidas em VHF Comunicações 3/1982), mais 2,15 para dBi [12].
- EIRP = potência − cabo + ganho TX.
- Sinal recebido = EIRP − perda esperada + ganho RX − cabo RX. S-meter IARU: S9 = −93 dBm, 6 dB por unidade.
- Ruído externo de acordo com ITU-R P.372 [13]: galáctico (Fa = 52 − 23 log f) mais artificial de acordo com o ambiente (cidade, residencial, rural, rural tranquila rural) ou uma temperatura de antena manuscrita.
- Tsys = Ta + Tpre + [290(Lc − 1) + 290(Fr − 1) ·Lc] / Gpre para os terminais da antena (fórmula Friis). A partir de 1.3,5 a estação receptora sempre possui um pré-amplificador de antena, parâmetro fixo: ruído figura 0,8 dB (Tpre = 59 K) e ganho 20 dB. Atrás estão o cabo (perda Lc) e o rádio, com ruído básico Fr número 6 dB. Com 1 dB cabo o cabo e rádio contribuição cai de cerca de 1160 K para 12 K: o ruído decide o céu, o ambiente eo pré-amplificador. O ganho de 20 dB é um valor típico escolhido pelo programa.
- S/N em SSB, CW e FT8 na banda de cada forma, em comparação com o limiar definido.
- Probabilidade para o período (a partir de 1.3.2): a evanescência dentro da hora é uma distribuição normal do S/N em torno do valor médio horário. Bray (QST, novembro 1961, p. 39, sobre as curvas de Norton 1959) dá uma amplitude de 13,5 dB sobre cerca de 100 milhas, ou seja, cerca de 7 dB abaixo e 7 acima da média, que quase cai em linha reta abaixo de 100 milhas (3,5 dB para 50 milhas); para uma conexão 'sólida' leva 7 dB do orçamento. Tomado ±7 dB como ±2σ: σ = 3,4 dB sobre 160 km, proporcional à distância abaixo. A probabilidade de um período exceder o limiar do caminho é

```math
P = \Phi\left(\frac{S/N - S/N_{soglia}}{\sigma}\right)
```

  com δ função de distribuição normal: margem 0 dB = 50%, +3,4 dB = 84%, +7 dB (a margem 'sólida' de Bray) = 98%. Não inclui a incerteza do modelo, que é maior.
- Vias Digitais: S/N em 2500 Hz em comparação com os limiares medidos a 50% de decodificação, sem informação prévia (AP). FT8 −21 dB e FT4 −17,5 dB no ruído branco; quando o mecanismo é troposcatter, os limiares são usados com evanescência "latitude média perturbada", FT8 −18,6 dB e FT4 −15,2 dB [21]. B e C têm tons 2 e 4 vezes maiores e, com o pequeno aumento do Doppler da troposfera de 144 MHz, o mesmo limiar. Na dispersão da aeronave o Doppler pode exceder os tons de Q65 -60A (1,7 Hz): há melhor 30B ou 15C. JT65A −25 dB [22]. A decodificação AP (nome do já conhecido ou fim do QSO) dá cerca de 2 dB extra para FT8 e 1,5 a 2,6 dB para Q65; não entra no limiar porque não é válido para todos os QSO. Os valores «−24 dB» que são frequentemente lidos para FT8 são o limite de relações WSJT-X ou descodificação AP, não o limite de 50%. Q65 Q65 Q65 [24]

## 13. Resposta e tempos de dados

Cada cálculo mede seu próprio tempo: perfis GFS (rede, análise, quebras obrigatórias de 20 s entre os lotes para o limite Open-Meteo), terreno Copernicus GLO-30 (com o download dos painéis, 15-30 MB cada, apenas a primeira vez), cálculo. A linha de tempo de resposta resume-os; no registro as linhas começam com TEMPI. Ao atualizar a grade, o registro também relata a corrida GFS usada, quando ela se tornou disponível e como os dados são antigos.

A partir de 1.3.2 você também pode escolher ICON-2I, o modelo da Agência ItaliaMeteo e Arpae na Itália em cerca de 2,2 km, através do Open-Meteo (modelo italia meteo arpae ícone 2i, duas corridas por dia, 3 dias). Abrange apenas a Itália e os mares próximos e tem níveis menos baixos do GFS (1000, 925, 850, 700, 500 hPa): para as condutas em altitude não é melhor do que o GFS, mas a grade fina descreve bem costas, ilhas e mar em 2 m, que é o canal de evaporação. As variáveis que um modelo não tem (limite de velocidade, temperatura da superfície...) removem-se da solicitação. A partir de 1.3.2 a fonte automática usa apenas NOMADS; Open-Meteo serve se o NOMADS não responder e para casos históricos. Com a caixa "Atualizar por si só" (iluminada por falha) a previsão é desclicada: na abertura, em cada nova corrida do GFS no NOMADS (cerca de 5 horas após o tempo da corrida) e quando a área visível sai por mais de um quarto da grade; no máximo uma tentativa a cada 15 minutos, nunca com um caso histórico.

Os pedidos Open-Meteo têm limites por minuto, por hora e por dia para cada endereço de internet. Os perfis baixados são salvos no disco (Dati/cache-gfs) para cada corrida e cada modelo: com a mesma corrida, que muda a cada 6 horas, os pontos já baixados não perguntam novamente. Com a fonte automática que você começa a partir de NOMADS e Open-Meteo só serve para pontos faltando; com o Open-Meteo somente, na hora ou no limite diário você para imediatamente e diz quando você tentar novamente. Casos históricos não são guardados.

## 14. Validar o modelo

A previsão deve ser comparada com conexões reais. O registro de cálculo mantém cada número; o arquivo do programa mantém anúncios e decodificações. Para 432 e 1296 MHz, onde os pontos são poucos, eles precisam de relatórios dos operadores: quem fez a conexão, a que horas, com que sinal. Compare por muitas horas o ganho esperado com o sinal medido diz se os limiares devem ser movidos.

Programas de teste usados para P.452 e ITM estão na pasta de ferramentas de código fonte; casos de teste ITU devem ser baixados separadamente, porque o programa não redistribui dados ITU.

## Fontes

1. NOAA/NCEP, Global Forecast System (GFS), modelo global a 0,25°, quatro corridas por dia.
2. Open-Meteo, API de previsão (open-meteo. com), modelo sem costura gfs, variáveis em níveis de pressão e metadados de corrida.
3. A Comissão considera que, em conformidade com o artigo 107.o, n.o 1, do TFUE, o auxílio é compatível com o mercado interno. Reserva: NASA/USGS Copernicus GLO-30 nas telhas terrestres "skadi" da AWS.
4. ITU-R P.453, índice de refração de rádio: sua fórmula e data de refração, com mapas de canais digitais (Grupo de Estudos 3, © ITU, uso pessoal e não comercial).
5. B. R. Bean, E. J. Dutton, Radio Meteorology, NBS Monograph 92, 1966: Quadro 6.5 e § 4.4.
6. ITU-R P.452-16, Procedimentos de previsão para a avaliação da interferência entre estações na superfície da Terra em frequências acima de 0,1 GHz: § 4.2 (diferenciação), eq. 45 (troposcatter), § 4.5 e eq. 49 (conduzido).
7. ITU-R P.834, Efeitos da refração troposférica na propagação de ondas de rádio.
8. ITU-R P.525, Cálculo da atenuação do espaço livre.
9. ITU-R P.526, Propagação por difração: eq. 31 (cutcheon) e § 3 (terra esférica).
10. B. Indermuehle, H. Suzuki, Trópospheric Ducting Prediction based on GFS Model Data at Inyarrimanha Ilgari Bundara, CSIRO Murchison Radio-Astronomy Observatory, Publications of the Astronomical Society of Australia, 2026 (arXiv 2608.12861).
11. D. E. Kerr, Propagação de Ondas de Rádio Curtas, MIT Radiation Laboratory Series vol. 13, 1951: eq. 17 e 18.
12. G. Hoch DL6WU, «Extremely Long Yagi Antenas», VHF Communications 3/1982, pp. 130 e segs., fig. 1 (medidas 432 e 1296 MHz de acordo com o comprimento do boom).
13. ITU-R P.372, Ruído de rádio: ruído galáctico e artificial para o ambiente.
14. NOAA/NCEP, NOMADS, filtro GRIB do GFS 0,25° tempo (nomads.ncep.noa.gov); formato WMO GRIB2, embalagem complexa com diferenças espaciais.
15. Open-Meteo, Previsão histórica API (modelo de arquivo de previsão de cerca de 2021).
16. LukiBox, TropoLink, design de rotas troposcatter com P.617, NBS TN101 e ITM flanqueados (GitHub, licença Apache 2.0).
17. ITU-R P.617-5, Técnicas de previsão de propagação e dados necessários para o projeto de sistemas de rádio-relay trans-horizontal, 2019.
18. RSGB, Manual VHF/UHF; Implementação DL2FZN (andi-f/troposcatter no GitHub, 2013).
19. W. F. Moler, D. B. Holden, "Tropospheric scatter propagation and atmospheric circulations", Journal of Research of the NBS 64D, 1960, doi 10.6028/jres.064d.014: sinal além do horizonte (1365 e 9380 MHz, no mar) e movimento vertical do ar.
20. Manual ARRL 2022 (99a ed.), § 19.4.3-19.4.4: Tempo e propagação troposféricos.
21. S. Franke, B. Somerville, J. Taylor, The FT4 and FT8 Communication Protocols, QEX julho/agosto 2020.
22. W3SZ, limiares de modo lento digital ( JT65, JT9, QRA64) e escolha de modo de acordo com a propagação, 2019.
23. QST, "The World Above 50 MHz", novembro de 2022: abertura de 14-15 de agosto de 2022 entre Manitoba e Kansas/Missouri.
24. J. Taylor K1JT, B. Somerville G4WJS, S. Franke K9AN, N. Palermo IV3NWV, Guia de Iniciação Rápida para Q65, 3 de abril de 2021 (wsjt.sourceforge.io).
25. P. L. Rice, A. G. Longley, K. A. Norton, A. P. Barsis, Transmission Loss Predictions for Tropospheric Communication Circuits, NBS Technical Note 101, 1967 edição da revista: § 9 (troposcatter, F(őd), H0), § 10 e Anexo III (climas de rádio e variabilidade ao longo do tempo).
26. Open-Meteo, Historical Weather API (revisão ECMWF ERA5 desde 1940; Copernicus Climate Change Service, licença CC BY 4.0).
27. I. Durre, X. Yin, R. S. Vose, S. Applequist, J. Arnfield, Integrated Global Radiosonde Archive (IGRA), versão 2, NOAA National Centers for Environmental Information, doi 10.7289/ V5X63K0Q (domínio público): formato de dados igra2-data-format.txt e lista de estações.
28. FM-DX Webserver (NoobishSVK e colaboradores, licença GPL-3.0) e lista pública de servidores servidores.fmdx. Org.
29. ITU-R P.452-18, Procedimentos de previsão para a avaliação da interferência entre estações na superfície da Terra em frequências acima de 0,1 GHz, 2023; casos de teste do grupo de estudo 3 (exemplos de validação), como coletados em I. Stevanovic, Py452 (GitHub).
30. NTIA/ITS, Modelo de Terraim Irregular (ITM) 1.2.2, código de referência e casos de teste ponto (GitHub NTIA/itm).
31. ITU-R M.1371, Características técnicas para um sistema de identificação automática utilizando múltiplos acessos de divisão de tempo na banda de frequência móvel marítima VHF.
32. Kystverket (Administração Costeira Norueguesa), dados AIS abertos em tempo real, fluxo IEC 62320-1 em 153.44.253.27:5631, licença NLOD.
