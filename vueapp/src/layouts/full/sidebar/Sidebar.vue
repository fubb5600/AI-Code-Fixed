<template>
    <!--Sidebar-->
    <v-navigation-drawer left
                         app
                         :permanent="$vuetify.display.mdAndUp"
                         :temporary="$vuetify.display.mdAndDown"
                         elevation="10"
                         v-model="drawer">
        <div>
            <div class="scrollnavbar">
                <v-list class="pa-2 " :opened="opened" @update:opened="opened = $event.slice(-1)">
                    <template v-for="(item, i) in sidebarMenu" :key="i">
                        <NavHeader :item="item" :index="i" class="leftPadding" />
                    </template>
                </v-list>
            </div>
        </div>
    </v-navigation-drawer>
    <!--PageHeader-->
    <v-app-bar elevation="0" class="v-topbar">
        <v-app-bar-nav-icon class="hidden-md-and-up" @click="drawer = !drawer" />
        <v-spacer />
        <div class="d-flex align-center justify-end">
            <Profile />
        </div>
    </v-app-bar>
</template>


<script setup lang="ts">
    import { ref, onMounted } from "vue";
    import sidebarItems from "./sidebarItem";
    import NavHeader from '../sidebar/navHeader/index.vue'
    import Profile from '../header/Profile.vue';

    const props = defineProps({ item: Object, level: Number });
    const sidebarMenu = ref(sidebarItems);
    const drawer = ref(undefined || true);
    const innerW = window.innerWidth;
    const opened = ref([]);


    onMounted(() => {
        if (innerW < 950) {
            drawer.value = !drawer.value;
        }
    });
</script>