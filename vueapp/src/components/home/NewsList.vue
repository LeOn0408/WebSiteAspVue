<template>
    <div class="news-list-wrapper">
        <!-- Error State -->
        <div v-if="error" class="error-state">
            <i class="bi bi-exclamation-triangle"></i>
            <p>{{ error }}</p>
            <button @click="loadArticles" class="retry-btn">
                {{ $t('buttons.retry') }}
            </button>
        </div>

        <!-- Articles -->
        <div v-else class="news-list">
            <template v-if="loading">
                <div v-for="n in limit" :key="`placeholder-${n}`" class="news-card">
                    <div class="skeleton-loader">
                        <div class="skeleton-line chip"></div>
                        <div class="skeleton-line title"></div>
                        <div class="skeleton-line"></div>
                        <div class="skeleton-line short"></div>
                    </div>
                </div>
            </template>

            <router-link v-else
                         v-for="article in displayedArticles"
                         :key="article.id"
                         :to="{ name: 'ArticlePage', params: { id: article.id } }"
                         class="news-card">
                <span v-if="article.tags.length" class="cat">
                    {{ article.tags.map((tag: any) => tag.title).join(', ') }}
                </span>
                <h3>{{ article.title }}</h3>
                <p>{{ truncateText(article.description, 160) }}</p>
                <span class="date">
                    {{ article.creationDate ? localeDate(article.creationDate) : '—' }}
                </span>
            </router-link>
        </div>

        <!-- View All Button -->
        <div v-if="showViewAll && !error" class="view-all-section">
            <router-link to="/blog" class="view-all-btn">
                {{ $t('home.read_more') }}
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
        props: {
            limit: {
                type: Number,
                default: 6,
            },
            showViewAll: {
                type: Boolean,
                default: true,
            },
        },
        data() {
            return {
                articles: [] as any[],
                error: null as string | null,
                loading: true,
            };
        },
        computed: {
            displayedArticles(): any[] {
                return this.articles.slice(0, this.limit);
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
                    const response = await articleService.getArticlesByPageAsync(1, this.limit);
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
            truncateText(text: string, length: number): string {
                if (!text) return '';
                const div = document.createElement('div');
                div.innerHTML = text;
                const plainText = div.textContent || div.innerText || '';
                return plainText.length > length ? plainText.substring(0, length) + '…' : plainText;
            },
        },
    });
</script>

<style scoped>
    .news-list-wrapper {
        max-width: 1080px;
        margin: 0 auto;
    }

    .news-list {
        display: grid;
        gap: 12px;
    }

    .news-card {
        display: grid;
        gap: 4px;
        justify-items: start;
        padding: 18px 20px;
        border: 1px solid #eceef1;
        border-radius: 12px;
        text-decoration: none;
        color: inherit;
        transition: border-color 0.15s, box-shadow 0.15s;
    }

        .news-card:hover {
            border-color: #d8dcfb;
            box-shadow: 0 4px 16px rgba(102, 126, 234, 0.08);
            color: inherit;
        }

        .news-card .cat {
            font-size: 11px;
            font-weight: 600;
            color: #667eea;
            background: #f0f2ff;
            padding: 3px 9px;
            border-radius: 999px;
            margin-bottom: 2px;
        }

        .news-card h3 {
            margin: 0;
            font-size: 15.5px;
            font-weight: 600;
            color: #2b2f36;
        }

        .news-card p {
            margin: 0;
            font-size: 13.5px;
            color: #8a8f98;
        }

        .news-card .date {
            font-size: 12px;
            color: #8a8f98;
        }

    /* Skeleton Loader */
    .skeleton-loader {
        display: flex;
        flex-direction: column;
        gap: 10px;
        width: 100%;
    }

    .skeleton-line {
        background: linear-gradient(90deg, #f6f7fb 25%, #e8ecf4 50%, #f6f7fb 75%);
        background-size: 200% 100%;
        animation: loading 1.5s infinite;
        border-radius: 8px;
        height: 16px;
    }

        .skeleton-line.chip {
            height: 20px;
            width: 72px;
            border-radius: 999px;
        }

        .skeleton-line.title {
            height: 20px;
            width: 70%;
        }

        .skeleton-line.short {
            width: 30%;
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
            font-size: 2.5rem;
            margin-bottom: 1rem;
        }

        .error-state p {
            margin-bottom: 1.5rem;
            font-size: 1rem;
        }

    .retry-btn {
        padding: 10px 20px;
        background: #667eea;
        color: #fff;
        border: none;
        border-radius: 10px;
        font-weight: 600;
        font-size: 14px;
        cursor: pointer;
        transition: background 0.15s;
    }

        .retry-btn:hover {
            background: #764ba2;
        }

    /* View All Button */
    .view-all-section {
        text-align: center;
        margin-top: 2.5rem;
    }

    .view-all-btn {
        display: inline-flex;
        align-items: center;
        gap: 8px;
        padding: 10px 20px;
        background: #667eea;
        color: #fff;
        text-decoration: none;
        border-radius: 10px;
        font-size: 14px;
        font-weight: 600;
        transition: background 0.15s;
    }

        .view-all-btn:hover {
            background: #764ba2;
            color: #fff;
        }
</style>
