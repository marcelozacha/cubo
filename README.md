![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![3D Math](https://img.shields.io/badge/3D%20Math-Linear%20Algebra-0A66C2?style=for-the-badge)

# Cube Renderer: Visualização 3D Interativa

**Descrição:**
Este projeto é uma aplicação Windows Forms escrita em C# projetada para visualizar um cubo 3D em rotação. Ele serve como uma demonstração prática e interativa de conceitos fundamentais de álgebra linear, especificamente geometria de coordenadas 3D e transformações geométricas (como rotação).

## Funcionalidades
*   **Rotação Interativa:** Permite observar o cubo rotacionando dinamicamente no espaço 3D.
*   **Visualização 3D:** Fornece uma representação visual clara de um cubo definido por vértices e arestas em um sistema de coordenadas cartesianas.
*   **Demonstração de Álgebra Linear:** Implementa a lógica de rotação, permitindo visualizar como transformações geométricas afetam as coordenadas.

## Configuração e Instalação
Antes de executar a aplicação, certifique-se de ter os seguintes pré-requisitos instalados:

1.  **.NET SDK:** Instale uma versão do .NET SDK compatível com este projeto (ex.: .NET 6.0 ou superior).
2.  **IDE:** Uma IDE compatível (como o Visual Studio) é recomendada para desenvolvimento e depuração.

Para compilar e executar a aplicação:
1.  Abra o arquivo de solução (`Cubo.slnx`) na sua IDE.
2.  Restaure os pacotes NuGet usando o comando: `dotnet restore`
3.  Compile o projeto usando o comando: `dotnet build`
4.  Execute a aplicação: `dotnet run`

## Uso
1.  **Execução:** Inicie a aplicação pressionando o botão Executar na sua IDE ou via linha de comando (`dotnet run`).
2.  **Interação:** O cubo aparecerá na tela e começará a rotacionar automaticamente.
3.  **Controles:** *(Adicione controles específicos aqui caso existam, ex.: "Use as setas do teclado para avançar a rotação manualmente.")* Nesta implementação, a observação da rotação automática é a forma principal de uso.

## Detalhes Técnicos e Conceito
O conceito matemático central demonstrado é a representação e transformação de pontos no espaço 3D usando álgebra linear.

*   **Vértices e Coordenadas:** A estrutura do cubo é definida por um conjunto de vértices fixos, cada um representado por coordenadas $(x, y, z)$.
*   **Matrizes de Transformação:** A rotação do cubo é obtida aplicando uma sequência de matrizes de transformação (ex.: rotação em torno dos eixos X, Y e Z). Quando um ponto de vértice $P$ passa por rotação, as novas coordenadas $P'$ são calculadas multiplicando o vetor do ponto pela matriz de rotação correspondente: $P' = R \cdot P$.
*   **Implementação:** A lógica reside principalmente em `Form1.cs`, gerenciando as atualizações gráficas contínuas e os cálculos matriciais necessários para um movimento fluido e realista.

## Contribuição
Contribuições são bem-vindas! Se você tem interesse em melhorar a visualização ou a matemática por trás dela:

1.  Faça um **Fork** do repositório.
2.  Crie uma **Branch** para suas alterações.
3.  **Implemente** novas funcionalidades ou correções de bugs (ex.: adicionar escala, rotação não uniforme ou formas geométricas mais complexas).
4.  **Teste** suas alterações com cuidado.
5.  Envie um **Pull Request** com documentação clara explicando as mudanças e um plano de testes abrangente.




![Captura de tela 2026 12 13 175729](Captura%20de%20tela%202026-12-13%20175729.png)


![Captura de tela 2026 12 15 001426](Captura%20de%20tela%202026-12-15%20001426.png)