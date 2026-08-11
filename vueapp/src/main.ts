import { createApp } from 'vue'
import router from './router'
import App from './App.vue'
import 'bootstrap';
import 'bootstrap/dist/css/bootstrap.min.css';
import "bootstrap-icons/font/bootstrap-icons.css";
import 'font-awesome/css/font-awesome.min.css';
import { i18n } from './i18n'
import { Logger } from './lib/services/Logger';
import store, { key } from './store';
import VueYandexMetrika from 'vue3-yandex-metrika'

store.commit('setPreferredLocale', i18n.global.locale.value as 'ru' | 'en')

const app = createApp(App);


router.beforeEach(async (to, from, next) => {
    if (!store.state.auth.isInitialized) {
        await store.dispatch('auth/init')
    }

    const isAuthenticated = store.state.auth.isLoggedIn

    if (to.matched.some(record => record.meta.requiresAuth)) {
        if (!isAuthenticated) {
            next({
                name: 'AccessDeniedPage',
                query: { redirect: encodeURIComponent(to.fullPath) }
            })
        } else {
            next()
        }
    } else {
        next()
    }
})

app.use(router)
app.use(store, key)
app.use(i18n)

const metrikaId = import.meta.env.VITE_YANDEX_METRIKA_ID
if (metrikaId && metrikaId !== '0') {
    app.use(VueYandexMetrika, {
        id: metrikaId,
        params: {
            clickmap: true,
            trackLinks: true,
            accurateTrackBounce: true,
            webvisor: true,
        },
        router: router,
        ignoreRoutes: ['/admin', '/login'],
    })
}

app.provide('logger', new Logger())
app.mount('#app')