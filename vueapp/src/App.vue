<template>
    <v-app>
        <v-main>
            <router-view />
        </v-main>
    </v-app>
</template>

<script setup lang="ts">
    import { useStore } from "vuex";

    const store = useStore();
   
    window.addEventListener('load', function (event) {
        if (localStorage.getItem('userGroup')) {
            store.commit('SETUSERGROUP', Number(localStorage.getItem('userGroup')))
        }
        if (localStorage.getItem('userAuth')) {
            const userAuth = JSON.parse(localStorage.getItem('userAuth')!);
            store.commit('SET_AUTH', userAuth);
        }
        if (localStorage.getItem('userData')) {
            const userData = JSON.parse(localStorage.getItem('userData'));
            store.commit('SET_USERDTA', userData);
        }
        console.log(store.state);
        console.log('重新更新');
    });
</script>

<style>
    /* 根據需要添加樣式 */
</style>
