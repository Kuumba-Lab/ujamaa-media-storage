

# Ujamaa Media Storage


Esta biblioteca foi criada para resolver o problema de upload e conversão de imagens na plataforma Ujamaa, tornando o gerenciamento de mídias simples, seguro e otimizado para web. Um dos principais recursos é a conversão automática de imagens para o formato WebP, que reduz o tempo de carregamento e o consumo de banda, melhorando a experiência do usuário.

## Funcionalidades

- Upload de arquivos de mídia (imagens, vídeos, documentos, etc.)
- Armazenamento seguro e organizado
- Recuperação e listagem de arquivos

## Estrutura

- `Interfaces/`: Interfaces para serviços de arquivo e armazenamento
- `Models/`: Modelos de dados para upload e configuração de ambiente
- `Services/`: Implementações dos serviços de manipulação e armazenamento de arquivos

## Como Usar

1. Importe os serviços necessários:
  ```csharp
  using UjamaaMediaStorage.Services;
  using UjamaaMediaStorage.Models;
  ```
2. Configure e utilize os serviços:
  ```csharp
  // Use injeção de dependencia
  var fileService = new FileService();
  var storageService = new StorageService();
  // Esse valor é demostrativo
  Stream stream = Stream.Null;

  // Exemplo de upload
  Stream webpStream = fileService.ImageToWebp(stream, "nome-imagem", 90)
  var uploadModel = new StorageUploadModel { 
    Stream = webpStream
    /* ... */
  };

  string fileUrl = await storageService.UploadFileAsync(uploadModel);
  ```

