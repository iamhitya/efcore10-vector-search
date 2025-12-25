using EFCore10VectorSimilaritySearch.Entities;
using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace EFCore10VectorSimilaritySearch.Database;

public class DataSeeder(IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
{
    public async Task SeedAsync(DbContext db, CancellationToken ct = default)
    {
        if (await db.Set<Document>().AnyAsync(ct))
        {
            return;
        }

        Document[] documents =
        [
            new Document
            {
                Id = Guid.NewGuid(),
                Title = "Introduction to Machine Learning",
                Content = "Machine learning is a subset of artificial intelligence that enables systems to learn and improve from experience without being explicitly programmed. It uses algorithms to analyze data, identify patterns, and make predictions or decisions. Common applications include image recognition, natural language processing, recommendation systems, and predictive analytics.",
            },
            new Document
            {
                Id = Guid.NewGuid(),
                Title = "Deep Learning Fundamentals",
                Content = "Deep learning is a branch of machine learning that uses neural networks with multiple layers to model and understand complex patterns in data. These networks can automatically learn representations from raw data, making them powerful for tasks like computer vision, speech recognition, and language translation. Deep learning has revolutionized fields such as autonomous vehicles and medical diagnosis.",
            },
            new Document
            {
                Id = Guid.NewGuid(),
                Title = "Entity Framework Core Best Practices",
                Content = "Entity Framework Core is a modern object-relational mapping framework for .NET applications. It provides a powerful way to work with databases using strongly-typed LINQ queries. Best practices include using async methods, implementing proper change tracking, optimizing queries with projections, and leveraging compiled queries for performance-critical scenarios.",
            },
            new Document
            {
                Id = Guid.NewGuid(),
                Title = "Vector Similarity Search Explained",
                Content = "Vector similarity search retrieves items based on the semantic similarity of their vector embeddings rather than exact keyword matches. This approach captures deeper contextual relationships between documents, enabling discovery of related content even if no terms overlap. With techniques like cosine similarity, the search engine can efficiently find items that are close in meaning, which is especially powerful for use cases such as semantic search, recommendation systems, and AI-driven applications.",
            },
            new Document
            {
                Id = Guid.NewGuid(),
                Title = "SQL Server Vector Search",
                Content = "SQL Server 2025 introduces native support for vector data types and similarity search operations. The VECTOR data type stores high-dimensional embeddings, and functions like VECTOR_DISTANCE enable efficient similarity queries. Combined with HNSW indexes, SQL Server can perform fast approximate nearest neighbor searches, making it ideal for AI-powered applications requiring semantic search capabilities.",
            },
            new Document
            {
                Id = Guid.NewGuid(),
                Title = "Natural Language Processing Techniques",
                Content = "Natural language processing enables computers to understand, interpret, and generate human language. Key techniques include tokenization, part-of-speech tagging, named entity recognition, sentiment analysis, and language modeling. Modern NLP leverages transformer architectures and large language models to achieve state-of-the-art performance on tasks like text classification, summarization, and question answering.",
            },
            new Document
            {
                Id = Guid.NewGuid(),
                Title = "Database Indexing Strategies",
                Content = "Effective database indexing is crucial for query performance. Common index types include B-tree indexes for range queries, hash indexes for equality lookups, and specialized indexes like full-text indexes for text search. Modern databases also support vector indexes for similarity search. Choosing the right indexing strategy depends on query patterns, data distribution, and performance requirements.",
            },
            new Document
            {
                Id = Guid.NewGuid(),
                Title = "RESTful API Design Principles",
                Content = "RESTful APIs follow architectural principles that make them scalable, maintainable, and easy to use. Key principles include using standard HTTP methods, stateless communication, resource-based URLs, and proper status codes. Good API design also involves versioning, pagination, filtering, and comprehensive documentation. These practices ensure APIs are intuitive and performant.",
            },
            new Document
            {
                Id = Guid.NewGuid(),
                Title = "Cloud Computing Architecture",
                Content = "Cloud computing provides on-demand access to computing resources over the internet. Common service models include Infrastructure as a Service, Platform as a Service, and Software as a Service. Cloud architectures leverage scalability, elasticity, and distributed systems to handle varying workloads. Key benefits include cost reduction, improved reliability, and global accessibility.",
            },
            new Document
            {
                Id = Guid.NewGuid(),
                Title = "Microservices Design Patterns",
                Content = "Microservices architecture decomposes applications into small, independent services that communicate over well-defined APIs. This approach offers benefits like independent deployment, technology diversity, and improved scalability. Common patterns include API gateways, service discovery, circuit breakers, and event-driven communication. However, microservices also introduce complexity in distributed systems management.",
            }
        ];

        foreach (var document in documents)
        {
            var embedding = await embeddingGenerator.GenerateAsync([document.Content], cancellationToken: ct);
            document.Embedding = new SqlVector<float>(embedding.Single().Vector);
        }

        db.Set<Document>().AddRange(documents);
        await db.SaveChangesAsync(ct);
    }
}