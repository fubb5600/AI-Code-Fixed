<template>
    <!--Sidebar-->
    <v-navigation-drawer left
                         :permanent="$vuetify.display.mdAndUp"
                         elevation="10"
                         app
                         :temporary="$vuetify.display.mdAndDown"
                         v-model="drawer">
        <div>
            <div class="scrollnavbar">
                <v-list class="pa-4" color="#fffff">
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
        <div class="d-flex align-center justify-space-between w-100">
            <div>
                <Notification />
            </div>
            <div>
                <v-btn class="mr-2 bg-primary" color="white" href="https://adminmart.com/templates/vuejs/?product_sortby=free" target="_blank">Download Free</v-btn>
                <Profile />
            </div>
        </div>
    </v-app-bar>
</template>


<script setup lang="ts">
    import { ref, onMounted } from "vue";
    import sidebarItems from "./sidebarItem";
    import NavHeader from '../sidebar/navHeader/index.vue'
    import Notification from '../header/Notification.vue';
    import Profile from '../header/Profile.vue';

    const props = defineProps({ item: Object, level: Number });
    const sidebarMenu = ref(sidebarItems);
    const drawer = ref(undefined || true);
    const innerW = window.innerWidth;

    onMounted(() => {
        if (innerW < 950) {
            drawer.value = !drawer.value;
        }
    });    
</script>