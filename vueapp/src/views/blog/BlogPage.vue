<template>
    <div class="blog-page">
        <div class="blog-inner">

            <!-- Page Head -->
            <div class="page-head">
                <h1>{{ $t('nav-menu.blog') }}</h1>
            </div>

            <!-- Error State -->
            <div v-if="error" class="error-state">
                <div class="error-icon">
                    <i class="bi bi-exclamation-circle"></i>
                </div>
                <h3>{{ $t('errors.title') }}</h3>
                <p>{{ error }}</p>
                <button @click="loadArticles" class="retry-btn">
                    {{ $t('buttons.retry') }}
                </button>
            </div>

            <!-- Articles -->
            <div v-else class="news-list">
                <template v-if="loading">
                    <div v-for="n in pageSize" :key="`placeholder-${n}`" class="news-card">
                        <div class="skeleton-loader">
                            <div class="skeleton-line chip"></div>
                            <div class="skeleton-line title"></div>
                            <div class="skeleton-line"></div>
                            <div class="skeleton-line short"></div>
                        </div>
                    </div>
                </template>

                <router-link v-else
                             v-for="article in articles"
                             :key="article.id"
                             :to="{ name: 'ArticlePage', params: { id: article.id } }"
                             class="news-card">
                    <span v-if="article.tags.length" class="cat">
                        {{ article.tags.map((tag: any) => tag.title).join(', ') }}
                    </span>
                    <h3>{{ article.title }}</h3>
                    <p>{{ truncateText(article.description, 180) }}</p>
                    <span class="date">
                        {{ article.creationDate ? localeDate(article.creationDate) : '—' }}
                    </span>
                </router-link>
            </div>

            <!-- Pagination -->
            <div class="pagination-wrapper" v-if="!loading && totalPages > 1">
                <div class="pagination">
                    <button class="pagination-btn prev"
                            @click="changePage(currentPage - 1)"
                            :disabled="currentPage === 1">
                        <i class="bi bi-chevron-left"></i>
                        {{ $t('pagination.prev') }}
                    </button>

                    <div class="pagination-pages">
                        <button v-for="page in visiblePages"
                                :key="page"
                                class="page-number"
                                :class="{ active: page === currentPage }"
                                @click="changePage(page)">
                            {{ page }}
                        </button>
                        <span class="page-ellipsis" v-if="showEndEllipsis">...</span>
                    </div>

                    <button class="pagination-btn next"
                            @click="changePage(currentPage + 1)"
                            :disabled="currentPage === totalPages">
                        {{ $t('pagination.next') }}
                        <i class="bi bi-chevron-right"></i>
                    </button>
                </div>

                <div class="pagination-info">
                    {{ $t('pagination.info', { current: currentPage, total: totalPages }) }}
                </div>
            </div>
        </div>
    </div>
</template>

<script lang="ts">
    import { defineComponent } from 'vue';
    import { ArticleService } from '@/api/services/ArticleService';
    import { Helper } from '../../lib/helper';

    export default defineComponent({
        name: 'BlogPage',
        data() {
            return {
                articles: [] as any[],
                currentPage: 1,
                pageSize: 9,
                totalPages: 0,
                error: null as string | null,
                loading: true,
            };
        },
        computed: {
            visiblePages(): number[] {
                const pages = [];
                const start = Math.max(1, this.currentPage - 2);
                const end = Math.min(this.totalPages, start + 4);

                for (let i = start; i <= end; i++) {
                    pages.push(i);
                }
                return pages;
            },
            showEndEllipsis(): boolean {
                return this.currentPage + 2 < this.totalPages;
            }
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
                    const response = await articleService.getArticlesByPageAsync(this.currentPage, this.pageSize);
                    this.articles = response.items || [];
                    this.totalPages = Math.ceil(response.totalCount / this.pageSize);
                } catch (error: any) {
                    this.error = error.message || this.$t('errors.default');
                } finally {
                    this.loading = false;
                }
            },
            localeDate(date: string) {
                return Helper.FormatDate(date);
            },
            changePage(page: number) {
                if (page < 1 || page > this.totalPages) return;
                this.currentPage = page;
                this.loadArticles();
                window.scrollTo({ top: 0, behavior: 'smooth' });
            },
            truncateText(text: string, length: number): string {
                if (!text) return '';
                const div = document.createElement('div');
                div.innerHTML = text;
                const plainText = div.textContent || div.innerText || '';
                return plainText.length > length ? plainText.substring(0, length) + '…' : plainText;
            }
        },
    });
</script>

<style scoped>
    .blog-inner {
        max-width: 1080px;
        margin: 0 auto;
        padding: 48px 56px;
    }

    /* Page Head */
    .page-head {
        margin-bottom: 32px;
    }

        .page-head h1 {
            font-size: clamp(26px, 3.6vw, 34px);
            font-weight: 700;
            letter-spacing: -0.025em;
            margin: 0 0 12px;
            color: #2b2f36;
        }

        .page-head p {
            margin: 0;
            font-size: 15px;
            color: #5c626b;
            max-width: 600px;
        }

    /* Articles — как на главной */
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
        padding: 4rem 2rem;
        border: 1px solid #eceef1;
        border-radius: 12px;
    }

    .error-icon {
        font-size: 3rem;
        color: #dc3545;
        margin-bottom: 1rem;
    }

    .error-state h3 {
        color: #2b2f36;
        margin-bottom: 0.5rem;
    }

    .error-state p {
        color: #8a8f98;
        margin-bottom: 1.5rem;
    }

    .retry-btn {
        padding: 10px 20px;
        background: #667eea;
        color: white;
        border: none;
        border-radius: 10px;
        font-size: 14px;
        font-weight: 600;
        cursor: pointer;
        transition: background 0.15s;
    }

        .retry-btn:hover {
            background: #764ba2;
        }

    /* Pagination */
    .pagination-wrapper {
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: 1rem;
        margin-top: 2.5rem;
    }

    .pagination {
        display: flex;
        align-items: center;
        gap: 0.5rem;
    }

    .pagination-btn {
        display: flex;
        align-items: center;
        gap: 0.5rem;
        padding: 8px 16px;
        border: 1px solid #eceef1;
        background: white;
        border-radius: 10px;
        cursor: pointer;
        transition: all 0.15s;
        font-size: 14px;
        font-weight: 600;
        color: #2b2f36;
    }

        .pagination-btn:not(:disabled):hover {
            border-color: #667eea;
            color: #667eea;
        }

        .pagination-btn:disabled {
            opacity: 0.4;
            cursor: not-allowed;
        }

    .pagination-pages {
        display: flex;
        gap: 4px;
    }

    .page-number {
        padding: 8px 12px;
        border: 1px solid #eceef1;
        background: white;
        border-radius: 10px;
        cursor: pointer;
        transition: all 0.15s;
        min-width: 40px;
        font-size: 14px;
        font-weight: 500;
        color: #2b2f36;
    }

        .page-number:hover {
            border-color: #667eea;
            color: #667eea;
        }

        .page-number.active {
            background: #667eea;
            color: white;
            border-color: transparent;
        }

    .page-ellipsis {
        padding: 8px 6px;
        color: #8a8f98;
    }

    .pagination-info {
        color: #8a8f98;
        font-size: 13px;
    }

    @media (max-width: 860px) {
        .blog-inner {
            padding: 28px 22px;
        }

        .pagination {
            flex-wrap: wrap;
            justify-content: center;
        }

        .pagination-pages {
            order: 3;
            width: 100%;
            justify-content: center;
            margin-top: 0.5rem;
        }
    }
</style>
