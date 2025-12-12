import { createApp } from 'vue'
import App from './App.vue'
import router from './router'; // �ޤJ Vue Router �����t�m
import store from './store'; // �ޤJ Vuex �����t�m
import axios from 'axios'; // �ޤJ Axios
import vuetify from './plugins/vuetify'; // �ޤJ Vuetify �����t�m
import "@/scss/style.scss";
import '@mdi/font/css/materialdesignicons.css'; // �ޤJ �r��ϼ�


// ���]����}�վ�
//axios.defaults.baseURL = process.env.NODE_ENV === 'production' ? '/StaffOpsPortal/' : '/';
/*axios.defaults.baseURL = '/';*/
axios.defaults.baseURL = (import.meta.env as any).VITE_API_BASE || (import.meta.env.PROD ? '/' : '/');

// 設置 axios 默認配置
axios.defaults.timeout = 10000; // 10秒超時
axios.defaults.withCredentials = false;

// 在開發環境中忽略 HTTPS 證書驗證
if (import.meta.env.DEV) {
    // 注意：這個設置在瀏覽器環境中不會生效，主要用於 Node.js 環境
    // 瀏覽器的 HTTPS 證書驗證由瀏覽器本身處理
    console.log('Development mode: HTTPS certificate validation handled by browser');
}

// �b�o�̳]�w Axios ���d�I��
axios.interceptors.request.use(config => {
    const jwtToken = localStorage.getItem('jwtToken');
    if (jwtToken) {
        config.headers.Authorization = `Bearer ${jwtToken}`;
    }
    console.log('Request config:', {
        url: config.url,
        method: config.method,
        baseURL: config.baseURL,
        headers: config.headers
    });
    return config;
});

axios.interceptors.response.use(response => {
    return response;
}, error => {
    if (error.response && error.response.status === 401) {
        if (error.response.data.Data.Data && error.response.data.Data.Data === 'NoPermissions') {
            router.push({ name: 'Dashboard' });
        }
        else {
            // �M��  JWT Token�B�ӤH���
            localStorage.removeItem('jwtToken');
            localStorage.removeItem('userGroup');
            localStorage.removeItem('userAuth');
            localStorage.removeItem('userData');

            // �M�� Vuex store �������
            store.commit('CLEAR_AUTH');
            store.commit('CLEAR_ROLE');
            store.commit('CLEAR_USERGROUP');
            store.commit('CLEAR_USERDTA');
            store.commit('CLEAR_PERSONALDTA');                   
            store.commit('CLEAR_USERINFO');     
            router.push({ name: 'Login' });
        }
    }
    return Promise.reject(error);
});


const app = createApp(App);

// �ۻs���� �v�����O
// el => ���� can ���O�������C binding => �ϥΫ��O�z�L�����ǻ����� �Cvnode => Vue �sĶ�����ͪ������`�I�C
app.directive('permission', (el, binding, vnode) => {
    const permissions = store.state.Auth as any;

    if (permissions == null) {
        return vnode.el.hidden = true;
    }

    const isIcon = el.className.includes('v-icon');
    const hasPermission = binding.value.includes(0) || permissions.some((obj: any) => binding.value.includes(obj));

    if (isIcon) {
        return vnode.el.hidden = !hasPermission;
    } else {
        return el.disabled = !hasPermission;
    }
});

// �ϥ� Vue Router
app.use(router);

// �ϥ� Vuex
app.use(store);

// �ϥ� Vuetify
app.use(vuetify);

app.mount('#app');
