# 📘 Projeto: Bernhoeft.GRT.Teste

## ✅ Decisões de Design e Implementação

### 1. Soft Delete com campo `Ativo`
Optamos por implementar soft delete utilizando a propriedade `Ativo`, permitindo preservar os dados no banco e manter histórico. Os endpoints de leitura e edição filtram apenas registros ativos, garantindo consistência e segurança.

### 2. Validação com FluentValidation
Toda entrada de dados é validada com FluentValidation antes de atingir a camada de aplicação. Isso previne requisições inválidas, como IDs negativos ou campos obrigatórios vazios, garantindo integridade e reduzindo lógica defensiva nos handlers.

### 3. Formatação de datas no padrão brasileiro
As datas foram formatadas no padrão `dd/MM/yyyy HH:mm` com conversão para horário local, visando melhor legibilidade e aderência ao padrão nacional. Os campos brutos (`DateTime`) foram mantidos apenas para uso interno.

### 4. Separação de responsabilidades entre Handler e Repository
A lógica de filtragem por `Ativo` foi **centralizada no repositório**, evitando duplicação e garantindo que todas as consultas retornem apenas dados válidos por padrão.

### 5. Evitar exposição da estratégia de soft delete
As respostas dos endpoints foram ajustadas para não expor a propriedade `Ativo`, mantendo a abstração da estratégia de persistência e evitando vazamento de detalhes internos da aplicação.

### 6. Conversores implícitos controlados
Conversores implícitos (`operator`) foram utilizados com cautela apenas em DTOs de leitura, evitando seu uso em comandos de escrita ou respostas sensíveis como `DELETE`, para manter controle total sobre os dados expostos.

### 7. Uso de `TrackingBehavior` em métodos de leitura
Métodos `GET` utilizam `AsNoTrackingWithIdentityResolution()` para melhorar performance e evitar rastreamento desnecessário de entidades, enquanto métodos de escrita mantêm o tracking padrão para persistência correta.

---

## 📝 Relato Técnico – Ajuste de Estrutura de Build e Conexão HTTPS/Swagger

Durante a manutenção do projeto, identifiquei problemas de duplicidade de geração de arquivos `obj/bin` dentro dos projetos. Isso estava causando conflitos de atributos e impedindo a subida correta da aplicação.

### Para resolver:

1. **Ajustei o `Directory.Build.props`**
   - Defini o `SolutionDir` quando ele vinha vazio
   - Com isso, garanti que o `OutputPath` e o `BaseIntermediateOutputPath` sempre apontem para a pasta `Build` na raiz da solução
   - **Resultado:** nada mais de geração duplicada de artefatos dentro dos projetos 

2. **Limpeza de pastas conflitantes**
   - Removi manualmente as pastas `Build` locais que estavam causando duplicidade
   - Após a limpeza: `dotnet run` voltou a funcionar normalmente 

---

### Segunda descoberta: Swagger offline e erros ao conectar

Depois disso, percebi que o Swagger não estava carregando, apresentando erro “Failed to fetch”.

#### A causa:
- Porta em uso (5000/5001)
- Certificado HTTPS sem confiança no sistema

#### Solução aplicada:
```bash
dotnet dev-certs https --trust
```

E, para evitar novo conflito de porta, subi com endereço alternativo usando:
```bash
dotnet run --project 1-Presentation/Bernhoeft.GRT.Teste.Api/Bernhoeft.GRT.Teste.Api.csproj --launch-profile Development --urls "http://localhost:5002"
```

Swagger finalmente feliz e comunicativo 

---

### 🔧 Próximas Recomendações

- Se for rodar fora da raiz da solução, continue usando `dotnet run --project ...` para evitar caminhos inválidos de saída
- Caso opte por HTTPS sempre, limpe e renove certificados de tempos em tempos:

dotnet dev-certs https --clean && dotnet dev-certs https --trust


