<template>
    <div class="about-page">
        <div class="about-inner">

            <!-- Head -->
            <div class="about-head">
                <h1>{{ $t('about.headName') }}</h1>
                <p>{{ $t('about.headBio') }}</p>
            </div>

            <!-- Facts -->
            <div class="facts">
                <div class="fact">
                    <span>{{ $t('home.hero.stack') }}</span>
                    <b>ASP.NET Core, Vue 3, PostgreSQL, Docker</b>
                </div>
                <div class="fact">
                    <span>{{ $t('home.hero.focus') }}</span>
                    <b>{{ $t('home.hero.focusValue') }}</b>
                </div>
            </div>

            <!-- Experience -->
            <div class="block-head"><h2>{{ $t('about.experience.title') }}</h2></div>
            <div class="jobs">
                <div class="job">
                    <div class="when">2023 — {{ $t('about.experience.now') }}</div>
                    <div>
                        <h3>{{ $t('about.experience.motorika.name') }}</h3>
                        <div class="role">{{ $t('about.experience.motorika.role') }}</div>
                        <p>{{ $t('about.experience.motorika.text') }}</p>
                    </div>
                </div>
                <div class="job">
                    <div class="when">2021 — 2023</div>
                    <div>
                        <h3>{{ $t('about.experience.konsultant.name') }}</h3>
                        <div class="role">{{ $t('about.experience.konsultant.role') }}</div>
                        <p>{{ $t('about.experience.konsultant.text') }}</p>
                    </div>
                </div>
            </div>

            <!-- Contact -->
            <div class="block-head"><h2>{{ $t('about.contact.title') }}</h2></div>
            <div class="contact-actions">
                <a href="https://t.me/aparshukov"
                   target="_blank" rel="noopener"
                   class="contact-btn telegram">
                    <i class="bi bi-telegram"></i>
                    <span>{{ $t('about.contact.telegram') }}</span>
                </a>
                <a href="https://max.ru/u/f9LHodD0cOKgALUNnlx2b6y6K7XHINMzpArYSmeyre2Ta5N10RlRoJ6NYIY"
                   target="_blank" rel="noopener"
                   class="contact-btn max">
                    <img src="@/assets/images/max-messenger-sign-logo.svg"
                         alt="MAX"
                         class="contact-icon" />
                    <span>{{ $t('about.contact.max') }}</span>
                </a>
            </div>
        </div>
    </div>
</template>

<script lang="ts">
    import { defineComponent } from 'vue';

    export default defineComponent({
        name: 'AboutPage',
    });
</script>

<style scoped>
    .about-inner {
        max-width: 1080px;
        margin: 0 auto;
        padding: 48px 56px;
    }

    /* Head */
    .about-head {
        margin-bottom: 32px;
    }

        .about-head h1 {
            font-size: clamp(26px, 3.6vw, 34px);
            font-weight: 700;
            letter-spacing: -0.025em;
            margin: 0 0 12px;
            color: #2b2f36;
        }

        .about-head p {
            margin: 0;
            font-size: 15px;
            color: #5c626b;
            max-width: 600px;
        }

    /* Facts */
    .facts {
        display: grid;
        grid-template-columns: repeat(2, 1fr);
        gap: 12px;
        margin-bottom: 40px;
    }

    .fact {
        border: 1px solid #eceef1;
        border-radius: 12px;
        padding: 14px 18px;
        display: grid;
        gap: 2px;
    }

        .fact span {
            font-size: 11.5px;
            font-weight: 600;
            color: #8a8f98;
            text-transform: uppercase;
            letter-spacing: 0.04em;
        }

        .fact b {
            font-size: 14px;
            font-weight: 600;
            color: #2b2f36;
        }

    /* Section head */
    .block-head {
        margin: 44px 0 18px;
    }

        .block-head h2 {
            margin: 0;
            font-size: 20px;
            font-weight: 700;
            letter-spacing: -0.015em;
            color: #2b2f36;
        }

    /* Jobs */
    .jobs {
        display: grid;
        gap: 24px;
    }

    .job {
        display: grid;
        grid-template-columns: 120px 1fr;
        gap: 20px;
    }

        .job .when {
            font-size: 12.5px;
            color: #8a8f98;
            padding-top: 2px;
            line-height: 1.5;
        }

        .job h3 {
            margin: 0;
            font-size: 15.5px;
            font-weight: 600;
            color: #2b2f36;
        }

        .job .role {
            font-size: 13px;
            color: #667eea;
            font-weight: 600;
            margin: 2px 0 8px;
        }

        .job p {
            margin: 0;
            font-size: 14px;
            color: #5c626b;
        }

    /* Contacts */
    .contact-actions {
        display: flex;
        gap: 12px;
        flex-wrap: wrap;
    }

    .contact-btn {
        display: inline-flex;
        align-items: center;
        gap: 8px;
        padding: 10px 20px;
        border-radius: 10px;
        color: white;
        text-decoration: none;
        font-size: 14px;
        font-weight: 600;
        transition: opacity 0.15s;
    }

        .contact-btn:hover {
            opacity: 0.88;
            color: white;
        }

        .contact-btn.telegram {
            background: #2aabee;
        }

        .contact-btn.max {
            background: linear-gradient(to left, #de6161, #2657eb);
        }

    .contact-icon {
        width: 18px;
        height: 18px;
        filter: brightness(0) invert(1);
    }

    @media (max-width: 860px) {
        .about-inner {
            padding: 28px 22px;
        }

        .facts {
            grid-template-columns: 1fr;
        }

        .job {
            grid-template-columns: 1fr;
            gap: 4px;
        }
    }
</style>
