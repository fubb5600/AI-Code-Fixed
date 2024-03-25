import { createRouter, createWebHashHistory } from 'vue-router';
import MainRoutes from './MainRoutes';
import AuthRoutes from './AuthRoutes';

const router = createRouter({
    history: createWebHashHistory(),
    routes: [
        MainRoutes,
        AuthRoutes
    ]
});


router.beforeEach(async (to, from, next) => {
    if (to.meta.requiresAuth) {
        const jwtToken = localStorage.getItem('jwtToken');
        if (jwtToken) {
            next();
        }
        else {
            next({ name: 'Login' });
        }
    }
    else {
        next();
    }
})






export default router;