<template>
    <!--Sidebar-->
    <v-navigation-drawer left
                         app
                         :permanent="$vuetify.display.mdAndUp"
                         :temporary="$vuetify.display.mdAndDown"
                         elevation="10"
                         v-model="drawer">
        <div>
            <div class="sidebar-brand pa-6">
                <LogoDark />
            </div>

            <!--<div class="separator d-none d-lg-block"></div>-->

            <div class="sidebar-user pa-4">
                <v-avatar icon="" size="80"></v-avatar>
            </div>
            <div class="scrollnavbar">
                <v-list class="pa-2" :opened="opened" @update:opened="opened = $event.slice(-1)">
                    <template v-for="(item, i) in filterItems" :key="i">
                        <NavHeader :item="item" :index="i" class="leftPadding" />
                    </template>
                </v-list>
            </div>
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
    import { ref, onMounted,computed } from "vue";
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

    // ¹LÂo­¶­±Åv­­
    const filterItems = computed(() => {
        return  sidebarMenu.value
        .filter(item  => hasPermission(item.permission, store));
    });
</script>

<style>
    .separator {
        border-bottom: 1px dashed #E0E0DE;
    }

    d-lg-block {
        display: block !important;
    }
</style>