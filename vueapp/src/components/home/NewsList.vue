<template>
    <div class="news-list-wrapper">
        <!-- Error State -->
        <div v-if="error" class="error-state">
            <i class="bi bi-exclamation-triangle"></i>
            <p>{{ error }}</p>
            <button @click="loadArticles" class="btn btn-primary">
                {{ $t('buttons.retry') }}
            </button>
        </div>

        <!-- Articles Grid -->
        <div v-else class="articles-grid">
            <article v-for="article in displayedArticles"
                     :key="article.id || article.placeholderId"
                     class="article-card"
                     :class="{ 'loading': loading }">
                <div class="card-content">
                    <!-- Skeleton Loader -->
                    <template v-if="loading">
                        <div class="skeleton-loader">
                            <div class="skeleton-title"></div>
                            <div class="skeleton-meta"></div>
                            <div class="skeleton-tags"></div>
                            <div class="skeleton-text"></div>
                            <div class="skeleton-text short"></div>
                            <div class="skeleton-button"></div>
                        </div>
                    </template>

                    <!-- Article Content -->
                    <template v-else>
                        <header class="article-header">
                            <h3 class="article-title">{{ article.title }}</h3>
                            <div class="article-meta">
                                <span class="author">
                                    <i class="bi bi-person"></i>
                                    {{ article.createdByUser?.userName || '—' }}
                                </span>
                                <span class="date">
                                    <i class="bi bi-calendar"></i>
                                    {{ article.creationDate ? localeDate(article.creationDate) : '—' }}
                                </span>
                            </div>
                        </header>

                        <div class="article-tags">
                            <span v-if="article.tags.length" class="tags">
                                <i class="bi bi-tags"></i>
                                {{ article.tags.map((tag: any) => tag.title).join(', ') }}
                            </span>
                            <span v-else class="no-tags">
                                {{ $t('articles.noTags') }}
                            </span>
                        </div>

                        <div class="article-excerpt" v-html="article.description"></div>

                        <footer class="article-footer">
                            <router-link :to="{ name: 'ArticlePage', params: { id: article.id } }"
                                         class="read-more-link">
                                {{ $t('buttons.readMore') }}
                                <i class="bi bi-arrow-right"></i>
                            </router-link>
                        </footer>
                    </template>
                </div>
            </article>
        </div>

        <!-- View All Button -->
        <div class="view-all-section">
            <router-link to="/blog" class="view-all-btn">
                <span>{{ $t('home.read_more') }}</span>
                <i class="bi bi-arrow-right"></i>
            </router-link>
        </div>
    </div>
</template>

<script lang="ts">
    import { defineComponent } from 'vue';
    import { ArticleService } from '@/api/services/ArticleService';
    import { Helper } from '../../lib/helper';

    export default defineComponent({
        name: 'NewsList',
        data() {
            return {
                articles: [] as any[],
                error: null as string | null,
                loading: true,
            };
        },
        computed: {
            displayedArticles(): any {
                if (this.loading) {
                    return Array.from({ length: 6 }, (_, index) => ({
                        placeholderId: `placeholder-${index}`,
                    }));
                }
                return this.articles.slice(0, 6); // 
            },
        },
        created() {
            this.loadArticles();
        },
        methods: {
            async loadArticles() {
                this.loading = true;
                this.error = null;
                try {
                    const articleService = new ArticleService();
                    const response = await articleService.getArticlesByPageAsync(1, 10);
                    this.articles = response.items || [];
                } catch (error: any) {
                    this.error = error.message || this.$t('errors.default');
                } finally {
                    this.loading = false;
                }
            },
            localeDate(date: string) {
                return Helper.FormatDate(date);
            },
        },
    });
</script>

<style scoped>
    .news-list-wrapper {
        max-width: 1200px;
        margin: 0 auto;
    }

    .articles-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
        gap: 2.5rem;
        margin-bottom: 3rem;
    }

    .article-card {
        background: white;
        border-radius: 20px;
        box-shadow: 0 4px 20px rgba(0, 0, 0, 0.06), 0 1px 3px rgba(0, 0, 0, 0.03);
        transition: all 0.4s cubic-bezier(0.4, 0, 0.2, 1);
        overflow: hidden;
        border: 1px solid rgba(0, 0, 0, 0.05);
        position: relative;
    }

        .article-card::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 4px;
            background: linear-gradient(90deg, #667eea 0%, #764ba2 100%);
            opacity: 0;
            transition: opacity 0.4s ease;
        }

        .article-card:hover {
            transform: translateY(-10px);
            box-shadow: 0 20px 40px rgba(0, 0, 0, 0.1), 0 8px 25px rgba(102, 126, 234, 0.15);
        }

            .article-card:hover::before {
                opacity: 1;
            }

    .card-content {
        padding: 2rem;
    }

    .article-header {
        margin-bottom: 1rem;
    }

    .article-title {
        font-size: 1.35rem;
        font-weight: 700;
        color: #1a202c;
        line-height: 1.4;
        margin-bottom: 0.85rem;
        display: -webkit-box;
        -webkit-line-clamp: 2;
        -webkit-box-orient: vertical;
        overflow: hidden;
        transition: color 0.3s ease;
    }

        .article-title:hover {
            color: #667eea;
        }

    .article-meta {
        display: flex;
        gap: 1.25rem;
        font-size: 0.875rem;
        color: #6c757d;
    }

        .article-meta span {
            display: flex;
            align-items: center;
            gap: 0.35rem;
            transition: color 0.3s ease;
        }

        .article-meta span:hover {
            color: #667eea;
        }

    .article-tags {
        margin-bottom: 1rem;
        font-size: 0.875rem;
    }

    .tags, .no-tags {
        color: #6c757d;
        display: flex;
        align-items: center;
        gap: 0.35rem;
        transition: color 0.3s ease;
    }

        .tags:hover, .no-tags:hover {
            color: #764ba2;
        }

    .article-excerpt {
        color: #495057;
        line-height: 1.7;
        margin-bottom: 1.5rem;
        display: -webkit-box;
        -webkit-line-clamp: 3;
        -webkit-box-orient: vertical;
        overflow: hidden;
    }

    .article-footer {
        border-top: 1px solid #e9ecef;
        padding-top: 1.25rem;
        position: relative;
    }

        .article-footer::after {
            content: '';
            position: absolute;
            bottom: -1px;
            left: 0;
            width: 0;
            height: 2px;
            background: linear-gradient(90deg, #667eea 0%, #764ba2 100%);
            transition: width 0.4s ease;
        }

        .article-footer:hover::after {
            width: 50%;
        }

    .read-more-link {
        display: inline-flex;
        align-items: center;
        gap: 0.5rem;
        color: #667eea;
        text-decoration: none;
        font-weight: 600;
        transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
    }

        .read-more-link:hover {
            color: #764ba2;
            gap: 0.75rem;
            transform: translateX(4px);
        }

    /* Skeleton Loader */
    .skeleton-loader {
        display: flex;
        flex-direction: column;
        gap: 1.25rem;
    }

    .skeleton-title,
    .skeleton-meta,
    .skeleton-tags,
    .skeleton-text,
    .skeleton-button {
        background: linear-gradient(90deg, #f6f7fb 25%, #e8ecf4 50%, #f6f7fb 75%);
        background-size: 200% 100%;
        animation: loading 1.5s infinite;
        border-radius: 8px;
    }

    .skeleton-title {
        height: 26px;
        width: 80%;
    }

    .skeleton-meta {
        height: 18px;
        width: 60%;
    }

    .skeleton-tags {
        height: 18px;
        width: 40%;
    }

    .skeleton-text {
        height: 18px;
    }

        .skeleton-text.short {
            width: 70%;
        }

    .skeleton-button {
        height: 40px;
        width: 130px;
        border-radius: 20px;
    }

    @keyframes loading {
        0% {
            background-position: 200% 0;
        }

        100% {
            background-position: -200% 0;
        }
    }

    /* Error State */
    .error-state {
        text-align: center;
        padding: 3rem;
        color: #dc3545;
    }

        .error-state i {
            font-size: 3rem;
            margin-bottom: 1rem;
        }

        .error-state p {
            margin-bottom: 1.5rem;
            font-size: 1.1rem;
        }

    /* View All Button */
    .view-all-section {
        text-align: center;
        margin-top: 3rem;
    }

    .view-all-btn {
        display: inline-flex;
        align-items: center;
        gap: 0.75rem;
        padding: 1rem 2.5rem;
        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        color: white;
        text-decoration: none;
        border-radius: 50px;
        font-weight: 600;
        transition: all 0.4s cubic-bezier(0.4, 0, 0.2, 1);
        box-shadow: 0 4px 15px rgba(102, 126, 234, 0.25), 0 2px 6px rgba(102, 126, 234, 0.15);
    }

        .view-all-btn:hover {
            transform: translateY(-3px);
            box-shadow: 0 12px 30px rgba(102, 126, 234, 0.35), 0 4px 12px rgba(102, 126, 234, 0.2);
            color: white;
            gap: 1rem;
        }

        .view-all-btn:active {
            transform: translateY(-1px);
            box-shadow: 0 6px 20px rgba(102, 126, 234, 0.3), 0 2px 8px rgba(102, 126, 234, 0.15);
        }

    /* Анимация появления */
    @keyframes fadeInUp {
        from {
            opacity: 0;
            transform: translateY(30px);
        }

        to {
            opacity: 1;
            transform: translateY(0);
        }
    }

    .article-card {
        animation: fadeInUp 0.6s cubic-bezier(0.4, 0, 0.2, 1) forwards;
        opacity: 0;
    }

    .article-card:nth-child(1) {
        animation-delay: 0.1s;
    }

    .article-card:nth-child(2) {
        animation-delay: 0.15s;
    }

    .article-card:nth-child(3) {
        animation-delay: 0.2s;
    }

    .article-card:nth-child(4) {
        animation-delay: 0.25s;
    }

    .article-card:nth-child(5) {
        animation-delay: 0.3s;
    }

    .article-card:nth-child(6) {
        animation-delay: 0.35s;
    }

/* Адаптивность */
    @media (max-width: 768px) {
        .articles-grid {
            grid-template-columns: 1fr;
            gap: 2rem;
        }

        .card-content {
            padding: 1.75rem;
        }

        .article-meta {
            flex-direction: column;
            gap: 0.75rem;
        }

        .view-all-btn {
            padding: 1rem 2rem;
            font-size: 1.05rem;
        }
    }

    @media (max-width: 480px) {
        .articles-grid {
            gap: 1.5rem;
        }

        .card-content {
            padding: 1.5rem;
        }

        .article-title {
            font-size: 1.2rem;
        }

        .view-all-btn {
            width: 100%;
            justify-content: center;
        }
    }
</style>