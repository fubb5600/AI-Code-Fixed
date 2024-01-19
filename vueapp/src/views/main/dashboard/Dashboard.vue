<template>
    <v-row>
        <v-col cols="12" md="4">
            <SignInTable />
        </v-col>
        <v-col cols="12" md="8">
            <v-row>
                <v-col cols="12">
                    <AnnouncePublish />
                </v-col>

                <v-col cols="12">
                    <EventCalendar />
                </v-col>
            </v-row>
        </v-col>
    </v-row>
</template>


<script setup lang="ts">
    import SignInTable from "@/views/main/dashboard/dashboardComponents/SignInTable.vue";
    import EventCalendar from "@/views/main/dashboard/dashboardComponents/EventCalendar.vue";
    import AnnouncePublish from "@/views/main/dashboard/dashboardComponents/AnnouncePublish.vue";
</script>



