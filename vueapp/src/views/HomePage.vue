<template>
    <div class="home-page">
        <div class="home-inner">
            <!-- Hero -->
            <section class="home-hero">
                <div class="hero-row">
                    <div class="hero-main">
                        <div class="hello">{{ $t('home.hero.name') }}</div>
                        <h1 class="hero-title">{{ $t('home.hero.title') }}</h1>
                        <p class="hero-text">{{ $t('home.hero.text') }}</p>
                        <div class="hero-actions">
                            <router-link to="/about" class="btn-primary">
                                {{ $t('nav-menu.about') }}
                            </router-link>
                        </div>
                    </div>
                    <div class="hero-facts">
                        <div class="fact">
                            <span>{{ $t('home.hero.stack') }}</span>
                            <b>.NET 10, Vue 3, PostgreSQL</b>
                        </div>
                        <div class="fact">
                            <span>{{ $t('home.hero.focus') }}</span>
                            <b>{{ $t('home.hero.focusValue') }}</b>
                        </div>
                    </div>
                </div>
            </section>

            <!-- News Section -->
            <section class="news-section">
                <div class="block-head">
                    <h2>{{ $t('home.news') }}</h2>
                    <router-link to="/blog">{{ $t('home.allNews') }}</router-link>
                </div>
                <NewsList :limit="3" :show-view-all="false" />
            </section>

            <!-- Games Section (временно скрыт)
            <section class="games-section">
                <div class="block-head">
                    <h2>{{ $t('nav-menu.games') }}</h2>
                    <a href="https://games.aparshukov.ru" target="_blank" rel="noopener">
                        {{ $t('home.allGames') }} ↗
                    </a>
                </div>
                <div class="games-row">
                    <a v-for="game in games" :key="game.title"
                       :href="game.url" target="_blank" rel="noopener"
                       class="game-mini">
                        <div class="g-icon">{{ game.icon }}</div>
                        <h3>{{ game.title }}</h3>
                        <p>{{ $t(game.description) }}</p>
                        <span class="g-link">{{ $t('home.play') }} ↗</span>
                    </a>
                </div>
            </section>
            -->
        </div>
    </div>
</template>

<script lang="ts">
    import { defineComponent } from 'vue'
    import NewsList from '@/components/home/NewsList.vue'

    export default defineComponent({
        name: 'HomePage',
        components: {
            NewsList
        },
        data() {
            return {
                games: [
                    {
                        icon: 'UT',
                        title: 'UT99Web',
                        description: 'home.games.ut99',
                        url: 'https://games.aparshukov.ru'
                    },
                    {
                        icon: 'Пр',
                        title: 'Парма',
                        description: 'home.games.parma',
                        url: 'https://games.aparshukov.ru'
                    },
                    {
                        icon: 'MG',
                        title: 'MiniGame Arcade',
                        description: 'home.games.arcade',
                        url: 'https://games.aparshukov.ru'
                    }
                ]
            }
        }
    })
</script>

<style scoped>
    .home-page {
        min-height: 100%;
    }

    .home-inner {
        max-width: 1080px;
        margin: 0 auto;
        padding: 48px 56px;
    }

    /* ── Hero ── */
    .home-hero {
        margin-bottom: 8px;
    }

    .hero-row {
        display: grid;
        grid-template-columns: minmax(0, 1.2fr) minmax(220px, 0.8fr);
        gap: 44px;
        align-items: start;
    }

    .hello {
        font-size: 13px;
        font-weight: 600;
        color: #667eea;
        margin-bottom: 10px;
    }

    .hero-title {
        font-size: clamp(26px, 3.6vw, 34px);
        font-weight: 700;
        letter-spacing: -0.025em;
        line-height: 1.2;
        margin: 0 0 14px;
        color: #2b2f36;
    }

    .hero-text {
        margin: 0 0 22px;
        font-size: 15px;
        color: #5c626b;
        max-width: 520px;
    }

    .hero-actions {
        display: flex;
        gap: 10px;
        flex-wrap: wrap;
    }

    .btn-primary,
    .btn-secondary {
        display: inline-block;
        font-size: 14px;
        font-weight: 600;
        padding: 10px 20px;
        border-radius: 10px;
        text-decoration: none;
        transition: all 0.15s;
    }

    .btn-primary {
        background: #667eea;
        color: #fff;
    }

        .btn-primary:hover {
            background: #764ba2;
            color: #fff;
        }

    .btn-secondary {
        border: 1px solid #eceef1;
        color: #667eea;
    }

        .btn-secondary:hover {
            border-color: #667eea;
            color: #667eea;
        }

    .hero-facts {
        display: grid;
        gap: 10px;
    }

        .hero-facts .fact {
            border: 1px solid #eceef1;
            border-radius: 10px;
            padding: 12px 16px;
            display: grid;
            gap: 2px;
        }

            .hero-facts .fact span {
                font-size: 11px;
                font-weight: 600;
                color: #8a8f98;
                text-transform: uppercase;
                letter-spacing: 0.04em;
            }

            .hero-facts .fact b {
                font-size: 13.5px;
                font-weight: 600;
                color: #2b2f36;
            }

    /* ── Section heads ── */
    .block-head {
        display: flex;
        align-items: baseline;
        justify-content: space-between;
        margin: 44px 0 18px;
        gap: 16px;
    }

        .block-head h2 {
            margin: 0;
            font-size: 20px;
            font-weight: 700;
            letter-spacing: -0.015em;
            color: #2b2f36;
        }

        .block-head a {
            font-size: 13px;
            font-weight: 600;
            color: #667eea;
            text-decoration: none;
        }

            .block-head a:hover {
                text-decoration: underline;
            }

    /* ── Games ── */
    .games-row {
        display: grid;
        grid-template-columns: repeat(3, 1fr);
        gap: 12px;
    }

    .game-mini {
        border: 1px solid #eceef1;
        border-radius: 12px;
        padding: 18px;
        display: grid;
        gap: 10px;
        justify-items: start;
        text-decoration: none;
        color: inherit;
        transition: border-color 0.15s, box-shadow 0.15s;
    }

        .game-mini:hover {
            border-color: #d8dcfb;
            box-shadow: 0 4px 16px rgba(102, 126, 234, 0.08);
            color: inherit;
        }

        .game-mini .g-icon {
            width: 44px;
            height: 44px;
            border-radius: 11px;
            background: linear-gradient(135deg, #667eea, #764ba2);
            display: grid;
            place-items: center;
            color: #fff;
            font-weight: 800;
            font-size: 14px;
        }

        .game-mini h3 {
            margin: 0;
            font-size: 14.5px;
            font-weight: 600;
            color: #2b2f36;
        }

        .game-mini p {
            margin: 0;
            font-size: 12.5px;
            color: #8a8f98;
        }

        .game-mini .g-link {
            font-size: 12.5px;
            font-weight: 600;
            color: #667eea;
        }

    @media (max-width: 860px) {
        .home-inner {
            padding: 28px 22px;
        }

        .hero-row {
            grid-template-columns: 1fr;
            gap: 24px;
        }

        .games-row {
            grid-template-columns: 1fr;
        }
    }
</style>
