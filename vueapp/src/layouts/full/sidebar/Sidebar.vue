<template>
    <!--Sidebar-->
    <v-navigation-drawer left
                         app
                         :permanent="$vuetify.display.mdAndUp"
                         :temporary="$vuetify.display.mdAndDown"
                         elevation="10"
                         v-model="drawer">
        <!--<div class="sidebar-brand pa-6" >-->
        <div class="sidebar-brand px-0">
            <!-- 改用方形容器 -->
            <div class="logo-wrapper px-0">
                <a class="logo">
                    <LogoDark class="logo-img" />
                </a>
            </div>

        </div>

        <!--<div class="separator d-none d-lg-block"></div>-->


        <div class="scrollnavbar">
            <v-list class="left" :opened="opened" @update:opened="opened = $event.slice(-1)">
                <template v-for="(item, i) in filterItems" :key="i">
                    <NavHeader :item="item" :index="i" class="leftPadding" />
                </template>
            </v-list>
        </div>

    </v-navigation-drawer>
    <!--PageHeader-->
    <v-app-bar class="v-topbar" elevation="0">
        <v-app-bar-nav-icon variant="text" @click.stop="drawer = !drawer" color="white"></v-app-bar-nav-icon>
        <v-spacer />
        <div class="d-flex align-center justify-end">
            <Notification />

            <Profile />
        </div>
    </v-app-bar>
</template>


<script setup lang="ts">
    import { ref, onMounted, computed } from "vue";
    import sidebarItems from "./sidebarItem";
    import NavHeader from '../sidebar/navHeader/index.vue'
    import Notification from '../header/Notification.vue';
    import Profile from '../header/Profile.vue';
    import LogoDark from '../Logo/LogoDark.vue';
    import hasPermission from '@/utils/hasPermissionUtils';
    import { useStore } from 'vuex';

    const props = defineProps({ item: Object, level: Number });
    const sidebarMenu = ref(sidebarItems);
    const drawer = ref(undefined || true);
    const innerW = window.innerWidth;
    const opened = ref([]);
    const store = useStore();

    onMounted(async () => {
        if (innerW < 950) {
            drawer.value = !drawer.value;
        }
    });

    //一般使用者不顯示選單功能: 用印管理、公告管理、帳號管理、權限管理
    const systemBackendArray = ref<string[]>(["StampManage", "AnnouncePublish", "SystemAccount", "Authority"]);

    // 過濾頁面權限
    const filterItems = computed(() => {
        const newMenu = JSON.parse(JSON.stringify(sidebarMenu.value));
        if (Number(store.state.Role) === 3) {
            const SystemBackendItem = newMenu.find(item => item.sysCode === "SystemBackend");
            SystemBackendItem.subItems = SystemBackendItem.subItems.filter(item => !systemBackendArray.value.includes(item.sysCode));
        }
        return newMenu.filter(item => hasPermission(item.permission, store));
    });
</script>

<style scoped>
    .separator {
        border-bottom: 1px dashed #E0E0DE;
    }

    .logo-wrapper {
        height: 182px;
        display: flex;
        justify-content: center;
        align-items: center;
        overflow: hidden;
        border-radius: 0;
    }

    .logo {
        width: 500px;
        height: 800px;
        display: flex;
       
        overflow: hidden;
        border-radius: 0;
    }

    


    
</style>