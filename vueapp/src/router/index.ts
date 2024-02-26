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

export default router;