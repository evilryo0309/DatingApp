import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { NotFoundComponent } from './errors/not-found/not-found.component';
import { ServerErrorComponent } from './errors/server-error/server-error.component';
import { TestErrorsComponent } from './errors/test-errors/test-errors.component';
import { HomeComponent } from './home/home.component';
import { MemberDetailComponent } from './members/member-detail/member-detail.component';
import { MemberListComponent } from './members/member-list/member-list.component';
import { ConversationComponent } from './messages/conversation/conversation.component';
import { InboxComponent } from './messages/inbox/inbox.component';
import { AuthGuard } from './_guards/auth.guard';
import { ConversationResolver, InboxResolver, MemberResolver, MembersResolver, PageTransition } from './_service/resolvers';

const withMember = { member: MemberResolver, messages: ConversationResolver };

const routes: Routes = [
  {
    path: '',
    runGuardsAndResolvers: 'always',
    resolve: { transition: PageTransition },
    children: [
      { path: '', component: HomeComponent, pathMatch: 'full' },
      {
        path: '',
        runGuardsAndResolvers: 'always',
        canActivate: [AuthGuard],
        children: [
          { path: 'members', component: MemberListComponent, resolve: { members: MembersResolver } },
          { path: 'members/:username', component: MemberDetailComponent, resolve: withMember },
          { path: 'messages', component: InboxComponent, resolve: { conversations: InboxResolver } },
          { path: 'messages/:username', component: ConversationComponent, resolve: withMember },
        ]
      },
      { path: 'errors', component: TestErrorsComponent },
      { path: 'not-found', component: NotFoundComponent },
      { path: 'server-error', component: ServerErrorComponent },
      { path: '**', component: NotFoundComponent },
    ]
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { scrollPositionRestoration: 'enabled' })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
