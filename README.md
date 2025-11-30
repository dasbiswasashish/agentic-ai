# agentic-ai

https://markhazleton.com/articles/architecting-agentic-services-in-net-9-semantic-kernel-enterprise-ai-architecture.html


#ingest-api
Reads the file and store embeddings in the Big Query table
┌───────────────────────────┐
│ Minimal API (Ingestion)   │
│  - Upload Document        │
│  - Chunk                  │
│  - Embed via Vertex AI    │
│  - Store in BigQuery      │
└──────────────┬────────────┘
               │
               ▼
┌─────────────────────────────┐
│ BigQuery (Document Store)   │
│ columns: id, chunk_text,    │
│ embedding (FLOAT64[])       │
└──────────────┬──────────────┘
